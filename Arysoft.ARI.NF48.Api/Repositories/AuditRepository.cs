using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Exceptions;
using Arysoft.ARI.NF48.Api.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Arysoft.ARI.NF48.Api.Repositories
{
    public class AuditRepository : BaseRepository<Audit>
    {
        // GETS

        public override async Task<Audit> GetAsync(Guid id, bool asNoTracking = false)
        {
            var query = Query(); // referencias de Query(), sin colecciones

            if (asNoTracking)
                query = query.AsNoTracking();

            var audit = await query.FirstOrDefaultAsync(a => a.ID == id);

            if (audit == null)
                return null;

            if (asNoTracking)
            {
                // Sin tracking no hay Entry(): consulta y asignación manual
                audit.AuditAuditors = await _context.Set<AuditAuditor>()
                    .AsNoTracking().Where(x => x.AuditID == id).ToListAsync();
                audit.AuditStandards = await _context.Set<AuditStandard>()
                    .AsNoTracking().Where(x => x.AuditID == id).ToListAsync();
                audit.AuditDocuments = await _context.Set<AuditDocument>()
                    .AsNoTracking().Where(x => x.AuditID == id).ToListAsync();
                audit.AuditStatusHistories = await _context.Set<AuditStatusHistory>()
                    .AsNoTracking().Where(x => x.AuditID == id).ToListAsync();
                audit.Notes = await _context.Set<Note>()
                    .AsNoTracking().Where(x => x.OwnerID == id).ToListAsync();
                audit.Sites = await _context.Set<Audit>()
                    .Where(a => a.ID == id)
                    .SelectMany(a => a.Sites)
                    .AsNoTracking()
                    .ToListAsync();
            }
            else
            {
                // Con tracking, EF hace el fixup de la relación
                var entry = _context.Entry(audit);
                await entry.Collection(a => a.AuditAuditors).LoadAsync();
                await entry.Collection(a => a.AuditStandards).LoadAsync();
                await entry.Collection(a => a.AuditDocuments).LoadAsync();
                await entry.Collection(a => a.AuditStatusHistories).LoadAsync();
                await entry.Collection(a => a.Notes).LoadAsync();
                await entry.Collection(a => a.Sites).LoadAsync();
            }

            return audit;
        } // GetAsync

        public async Task LoadListRelationsAsync(IList<Audit> audits)
        {
            if (audits == null || audits.Count == 0) return;

            var ids = audits.Select(a => a.ID).ToList();

            await _context.Set<AuditAuditor>()
                .Where(x => ids.Contains(x.AuditID))
                .Include(x => x.AuditStandards)
                .LoadAsync();
            await _context.Set<AuditStandard>().Where(x => ids.Contains(x.AuditID)).LoadAsync();
            await _context.Set<AuditDocument>().Where(x => ids.Contains(x.AuditID)).LoadAsync();
            await _context.Set<Note>().Where(x => ids.Contains(x.OwnerID)).LoadAsync();
            //await _context.Set<Site>().Where(x => ids.Contains(x.AuditID)).LoadAsync();

            foreach (var audit in audits)
            {
                var entry = _context.Entry(audit);
                entry.Collection(a => a.AuditAuditors).IsLoaded = true;
                entry.Collection(a => a.AuditStandards).IsLoaded = true;
                entry.Collection(a => a.AuditDocuments).IsLoaded = true;
                entry.Collection(a => a.Notes).IsLoaded = true;
                //entry.Collection(a => a.Sites).IsLoaded = true;
            }
        } // LoadListRelationsAsync 

        public Audit GetNextAudit(Guid? ownerID, DateTime? initialDate, AuditNextAuditOwnerType owner)
        {  
            var items = _model
                .Include(a => a.AuditAuditors)
                .Include(a => a.AuditStandards)
                .Include(a => a.AuditDocuments)
                .Include(a => a.Notes)
                .Include(a => a.Sites);

            if (initialDate == null) initialDate = DateTime.UtcNow;

            items = items.Where(a =>
                a.StartDate >= initialDate
                && a.Status != AuditStatusType.Nothing
                && a.Status < AuditStatusType.Canceled
                // && a.AuditCycle.Status != StatusType.Nothing
            );

            if (ownerID != null && ownerID != Guid.Empty)
            {
                switch (owner)
                {
                    case AuditNextAuditOwnerType.Organization:
                        items = items.Where(a => a.OrganizationID == ownerID);
                        break;
                    case AuditNextAuditOwnerType.AuditCycle:
                        items = items.Where(a => a.AuditStandards
                            .Where(aas => aas.AuditCycleID == ownerID)
                            .Any()
                        );
                        break;
                    case AuditNextAuditOwnerType.Auditor:
                        items = items.Where(a => a.AuditAuditors.Any(aa => aa.AuditorID == ownerID && aa.Status == StatusType.Active));
                        break;
                    default:
                        throw new BusinessException("Invalid owner type for next audit.");
                }
            }

            items = items.OrderBy(a => a.StartDate);

            return items.FirstOrDefault();
        } // GetNextAudit

        /// <summary>
        /// Para el LISTADO de organizaciones: obtiene la próxima auditoría de cada una
        /// con un número fijo de queries (sin importar cuántas organizaciones haya), en
        /// lugar de un GetNextAudit por fila. Aplica los mismos filtros que GetNextAudit
        /// (StartDate >= initialDate, Status distinto de Nothing y menor que Canceled).
        /// Devuelve un diccionario OrganizationID -> Audit; las organizaciones sin
        /// próxima auditoría no aparecen. Los Audit quedan rastreados en el contexto de
        /// este repositorio con todo lo que lee AuditMapping.AuditToItemListDto ya
        /// cargado, así que el mapping no dispara lazy loading.
        /// </summary>
        /// <param name="organizationIDs">IDs de las organizaciones de la página</param>
        /// <param name="initialDate">Fecha desde la cual buscar (por default, ahora)</param>
        public async Task<Dictionary<Guid, Audit>> GetNextAuditsByOrganizationsAsync(
            IList<Guid> organizationIDs,
            DateTime? initialDate = null)
        {
            var result = new Dictionary<Guid, Audit>();

            if (organizationIDs == null || organizationIDs.Count == 0)
                return result;

            var fromDate = initialDate ?? DateTime.UtcNow; // Igual que GetNextAudit
            // Guid? para que compile igual si Audit.OrganizationID es nullable o no
            var ids = organizationIDs.Select(id => (Guid?)id).ToList();

            // 1) ID de la próxima auditoría por organización (un solo query, resuelto en SQL)
            var nextAuditIDs = await _model
                .Where(a =>
                    ids.Contains(a.OrganizationID)
                    && a.StartDate >= fromDate
                    && a.Status != AuditStatusType.Nothing
                    && a.Status < AuditStatusType.Canceled)
                .GroupBy(a => a.OrganizationID)
                .Select(g => g
                    .OrderBy(a => a.StartDate)
                    .ThenBy(a => a.ID)
                    .Select(a => a.ID)
                    .FirstOrDefault())
                .ToListAsync();

            if (nextAuditIDs.Count == 0)
                return result;

            // 2) Las auditorías, con su Organization y Sites (una sola colección en el Include)
            var audits = await _model
                .Include(a => a.Organization)
                .Include(a => a.Sites)
                .Where(a => nextAuditIDs.Contains(a.ID))
                .ToListAsync();

            var auditIDs = audits.Select(a => a.ID).ToList();

            // 3) Auditores, con su Auditor y los AuditStandards (+ Standard) que atiende cada uno
            await _context.Set<AuditAuditor>()
                .Where(aa => auditIDs.Contains(aa.AuditID))
                .Include(aa => aa.Auditor)
                .Include(aa => aa.AuditStandards.Select(s => s.Standard))
                .LoadAsync();

            // 4) Estándares de la auditoría, con su AuditCycle y Standard
            await _context.Set<AuditStandard>()
                .Where(s => auditIDs.Contains(s.AuditID))
                .Include(s => s.AuditCycle)
                .Include(s => s.Standard)
                .LoadAsync();

            // 5) Documentos, con su relación a AuditStandards (para AuditStandard.AuditDocuments.Count)
            await _context.Set<AuditDocument>()
                .Where(d => auditIDs.Contains(d.AuditID))
                .Include(d => d.AuditStandards)
                .LoadAsync();

            // 6) Notas
            await _context.Set<Note>()
                .Where(n => auditIDs.Contains(n.OwnerID))
                .LoadAsync();

            // Sin esto, el proxy de lazy loading vuelve a consultar la BD la primera vez
            // que se lee cada colección, aunque ya esté poblada por el fixup.
            foreach (var audit in audits)
            {
                var auditEntry = _context.Entry(audit);
                auditEntry.Collection(a => a.AuditAuditors).IsLoaded = true;
                auditEntry.Collection(a => a.AuditStandards).IsLoaded = true;
                auditEntry.Collection(a => a.AuditDocuments).IsLoaded = true;
                auditEntry.Collection(a => a.Notes).IsLoaded = true;
                auditEntry.Collection(a => a.Sites).IsLoaded = true;

                foreach (var auditAuditor in audit.AuditAuditors ?? new List<AuditAuditor>())
                {
                    _context.Entry(auditAuditor).Collection(aa => aa.AuditStandards).IsLoaded = true;
                }

                foreach (var auditStandard in audit.AuditStandards ?? new List<AuditStandard>())
                {
                    var auditStandardEntry = _context.Entry(auditStandard);
                    auditStandardEntry.Collection(s => s.AuditAuditors).IsLoaded = true;
                    auditStandardEntry.Collection(s => s.AuditDocuments).IsLoaded = true;
                }

                var organizationID = (Guid?)audit.OrganizationID;
                if (organizationID.HasValue && organizationID.Value != Guid.Empty)
                    result[organizationID.Value] = audit;
            }

            return result;
        } // GetNextAuditsByOrganizationsAsync

        public async Task<bool> HasAuditorAnAudit(
            Guid auditorID, 
            DateTime startDate, 
            DateTime endDate, 
            Guid? auditExceptionID)
        {
            var items = _model
                .Include(a => a.AuditAuditors)
                .Where(a =>
                    a.AuditAuditors.Any(aa => 
                        aa.AuditorID == auditorID
                        && aa.Status == StatusType.Active)
                    && (a.StartDate <= endDate && a.EndDate >= startDate) 
                    && a.Status != AuditStatusType.Nothing 
                    && a.Status < AuditStatusType.Canceled
                );

            if (auditExceptionID != null && auditExceptionID != Guid.Empty)
            {
                items = items.Where(a => a.ID != auditExceptionID);
            }

            return await items.AnyAsync();
        } // HasAuditorAudit

        /// <summary>
        /// Permite saber si ya existe una auditoria en un ciclo con 
        /// el standard y step indicado
        /// </summary>
        /// <param name="auditCycleID"></param>
        /// <param name="standardID"></param>
        /// <param name="step"></param>
        /// <param name="auditExceptionID"></param>
        /// <returns></returns>
        public async Task<bool> IsAnyStandardStepAuditInAuditCycle(
            Guid auditCycleID,
            Guid standardID,
            AuditStepType step,
            Guid? auditExceptionID)
        {
            //var items = _model
            //    .Include(a => a.AuditStandards)
            //    .Where(a =>
            //        a.AuditCycleID == auditCycleID
            //        && a.AuditStandards.Any(asd =>
            //            asd.StandardID == standardID
            //            && asd.Step == step
            //            && asd.Status == StatusType.Active)
            //        && a.Status != AuditStatusType.Nothing
            //        && a.Status < AuditStatusType.Canceled
            //    );

            var items = _model
                .Include(a => a.AuditStandards)
                .Include("AuditStandards.AuditCycle")
                .Where(a => a.AuditStandards.Where(asd => 
                    asd.AuditCycleID == auditCycleID
                    && (asd.AuditCycle != null && asd.AuditCycle.StandardID == standardID) // #CHANGE_CYCLES: Temporal el null, hasta garantizar que todos los AuditStandards tengan un AuditCycle
                    && asd.Step == step
                    && asd.Status == StatusType.Active
                    ).Any()
                );

            if (auditExceptionID != null && auditExceptionID != Guid.Empty)
            {
                items = items.Where(a => a.ID != auditExceptionID);
            }

            return await items.AnyAsync();
        } // IsAnyStandardStepAuditInAuditCycle

        /// <summary>
        /// Busca si existe alguna auditoría en un ciclo de auditorías con
        /// el Step indicado y la devuelve, de lo contrario devuelve null
        /// </summary>
        /// <param name="step"></param>
        /// <param name="auditCycleID"></param>
        /// <returns></returns>
        public async Task<Audit> GetAuditStepInAuditCycleAsync(
            AuditStepType step,
            Guid auditCycleID
            )
        {
            var items = _model
                .Include(a => a.AuditStandards)
                .Where(a =>
                    a.AuditStandards.Any(asd =>
                        asd.Step == step
                        && asd.AuditCycleID == auditCycleID
                        && asd.Status == StatusType.Active)
                    && a.Status != AuditStatusType.Nothing
                    && a.Status < AuditStatusType.Canceled
                );

            return await items.FirstOrDefaultAsync();
        } // IsAnyAuditInAuditCycleAsync

        /// <summary>
        /// Busca si existe alguna auditoría en un ciclo de auditorías con 
        /// el estándar indicado
        /// </summary>
        /// <param name="standardID"></param>
        /// <param name="auditCycleID"></param>
        /// <returns></returns>
        [Obsolete("El modelo de AuditCycleStandards ya no va a ser utilizado")]
        public async Task<bool> IsAnyStandardInAuditForAuditCycleAsync(
            Guid standardID,
            Guid auditCycleID
            )
        {
            var items = _model
                .Include(a => a.AuditStandards)
                .Where(a =>
                    //a.AuditCycleID == auditCycleID
                    a.AuditStandards.Any(asd =>
                        asd.StandardID == standardID
                        && asd.Status == StatusType.Active)                    
                    && a.Status != AuditStatusType.Nothing
                    && a.Status < AuditStatusType.Canceled
                );

            return await items.AnyAsync();
        } // IsAnyAuditInAuditCycleAsync

        // Auditorías cuyo Status debe cambiar por fechas. Con tracking, sin colecciones.
        public List<Audit> GetPendingStatusChange(DateTime now)
        {
            var today = now.Date;

            return _model
                .Where(a => a.EndDate != null
                    && ((a.Status == AuditStatusType.Confirmed
                            && a.StartDate <= now && a.EndDate >= today)
                        || ((a.Status == AuditStatusType.Confirmed
                                || a.Status == AuditStatusType.InProcess)
                            && a.EndDate < today)))
                .ToList();
        } // GetPendingStatusChange

        // UPDATE

        /// <summary>
        /// Adds audit status change histories and related notes to the context.
        /// </summary>
        /// <param name="histories">The audit status histories to add.</param>
        /// <param name="notes">The notes associated with the status changes.</param>
        public void AddStatusChangeLogs(
            IEnumerable<AuditStatusHistory> histories,
            IEnumerable<Note> notes)
        {
            _context.Set<AuditStatusHistory>().AddRange(histories);
            _context.Set<Note>().AddRange(notes);
        }

        // DELETE

        /// <summary>
        /// Elimina de forma directa con sentencias SQL porque con
        /// entityframwork NO SE PUEDE BORRAR EN CASCADA, se apendeja XD
        /// </summary>
        /// <param name="item"></param>
        public new void Delete(Audit item)
        {
            if (item.AuditAuditors != null && item.AuditAuditors.Count > 0)
            {
                foreach (var auditAuditor in item.AuditAuditors)
                {
                    _context.Database.ExecuteSqlCommand( // Para borrar en cascada la tabla intermedia
                        "DELETE FROM AuditAuditorsStandards WHERE AuditAuditorID = {0}", auditAuditor.ID);
                }
                _context.Database.ExecuteSqlCommand( 
                    "DELETE FROM AuditAuditors WHERE AuditID = {0}", item.ID);
            }

            if (item.AuditDocuments != null && item.AuditDocuments.Count > 0)
            {
                foreach (var auditDocument in item.AuditDocuments)
                {
                    _context.Database.ExecuteSqlCommand( // Para borrar en cascada la tabla intermedia
                        "DELETE FROM AuditDocumentsStandards WHERE AuditDocumentID = {0}", auditDocument.ID);
                }
                _context.Database.ExecuteSqlCommand(
                    "DELETE FROM AuditDocuments WHERE AuditID = {0}", item.ID);
            }

            if (item.AuditStandards != null && item.AuditStandards.Count > 0)
            {   
                _context.Database.ExecuteSqlCommand(
                    "DELETE FROM AuditStandards WHERE AuditID = {0}", item.ID);
            }

            if (item.AuditStatusHistories != null && item.AuditStatusHistories.Count > 0)
            {
                _context.Database.ExecuteSqlCommand(
                    "DELETE FROM AuditStatusHistories WHERE AuditID = {0}", item.ID);
            }

            if (item.Notes != null && item.Notes.Count > 0)
            {
                _context.Database.ExecuteSqlCommand( // Para borrar en cascada la tabla intermedia
                    "DELETE FROM Notes WHERE OwnerID = {0}", item.ID);
            }

            _context.Database.ExecuteSqlCommand( // Para borrar en cascada la tabla intermedia
                "DELETE FROM AuditSites WHERE AuditID = {0}", item.ID);

            _context.Database.ExecuteSqlCommand(
                "DELETE FROM Audits WHERE AuditID = {0}", item.ID);
            //_context.Entry(item).State = EntityState.Deleted;
        }

        public new async Task DeleteTmpByUserAsync(string username)
        {
            var items = await _model
                .Include(o => o.AuditAuditors)
                .Include(o => o.AuditStandards)
                .Include(o => o.AuditDocuments)
                .Include(o => o.Notes)
                .Where(m =>
                    m.UpdatedUser.ToUpper() == username.ToUpper().Trim()
                    && m.Status == AuditStatusType.Nothing
                ).ToListAsync();

            foreach (var item in items)
            {
                //_context.Database.ExecuteSqlCommand( // Para borrar en cascada la tabla intermedia
                //    "DELETE FROM AuditSites WHERE AuditID = {0}", item.ID);

                //_model.Remove(item);
                Delete(item); // Usar el método Delete para borrar en cascada
            }
        } // DeleteTmpByUserAsync

        #region SITES

        public async Task<Site> GetSiteAsync(Guid siteID)
        {
            return await _context.Set<Site>()
                .FirstOrDefaultAsync(s => s.ID == siteID);
        } // GetSiteAsync

        public async Task<Audit> GetWithSitesAsync(Guid id)
        {
            return await _model
                .Include(a => a.Sites)
                .FirstOrDefaultAsync(a => a.ID == id);
        } // GetWithSitesAsync

        //public async Task AddSiteAsync(Guid id, Guid siteID)
        //{
        //    var _siteRepository = _context.Set<Site>();

        //    var foundItem = await _model.FindAsync(id)
        //        ?? throw new BusinessException("The audit to add a site was not found");
        //    var itemSite = await _siteRepository.FindAsync(siteID)
        //        ?? throw new BusinessException("The site you are trying to relate to the audit was not found.");

        //    if (foundItem.Sites.Contains(itemSite))
        //        throw new BusinessException("The audit already has the site related.");

        //    if (itemSite.Status != StatusType.Active)
        //        throw new BusinessException("The site you are trying to relate to the audit is not active.");

        //    foundItem.Sites.Add(itemSite);
        //} // AddSiteAsync

        //public async Task DelSiteAsync(Guid id, Guid siteID)
        //{
        //    var _siteRepository = _context.Set<Site>();

        //    var foundItem = await _model.FindAsync(id)
        //        ?? throw new BusinessException("The audit to delete a site was not found");
        //    var itemSite = await _siteRepository.FindAsync(siteID)
        //        ?? throw new BusinessException("The site associated with the audit was not found when trying to delete it.");

        //    if (!foundItem.Sites.Contains(itemSite))
        //        throw new BusinessException("The site is not related to the audit.");

        //    foundItem.Sites.Remove(itemSite);
        //} // DelSiteAsync

        #endregion // SITES

        // AUDIT STATUS HISTORIES

        public void AddStatusHistory(AuditStatusHistory statusHistory)
        {
            _context.Set<AuditStatusHistory>().Add(statusHistory);
        } // AddStatusHistory
    }
}