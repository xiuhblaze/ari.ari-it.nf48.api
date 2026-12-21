using Arysoft.ARI.NF48.Api.CustomEntities;
using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Exceptions;
using Arysoft.ARI.NF48.Api.IO;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.QueryFilters;
using Arysoft.ARI.NF48.Api.Repositories;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Arysoft.ARI.NF48.Api.Services
{
    public class AuditService
    {
        public readonly AuditRepository _repository;

        // CONSTRUCTOR

        public AuditService()
        {
            _repository = new AuditRepository();
        }

        // METHODS

        public async Task<PagedList<Audit>> Gets(AuditQueryFilters filters)
        {
            // Primero sincroniza el Status, así los filtros ven el Status real
            SyncStatusByDate();

            var items = _repository.Query();

            // Filters

            if (filters.OrganizationID.HasValue && filters.OrganizationID.Value != Guid.Empty)
            {
                items = items.Where(e => e.OrganizationID == filters.OrganizationID.Value);
            }

            if (filters.AuditCycleID.HasValue && filters.AuditCycleID.Value != Guid.Empty)
            {
                items = items.Where(e => e.AuditStandards
                    .Any(asd => asd.AuditCycleID == filters.AuditCycleID.Value));
            }

            if (filters.AuditorID.HasValue && filters.AuditorID.Value != Guid.Empty)
            {
                items = items.Where(e => e.AuditAuditors
                    .Any(aa => aa.AuditorID == filters.AuditorID.Value));
            }

            if (filters.StandardID.HasValue && filters.StandardID.Value != Guid.Empty)
            {
                items = items.Where(e => e.AuditStandards
                    .Any(ads => ads.AuditCycle.StandardID == filters.StandardID.Value));
            }

            if (!string.IsNullOrEmpty(filters.Text))
            {
                var text = filters.Text.ToLower().Trim();
                items = items.Where(e =>
                    e.Description.ToLower().Contains(text)
                    || e.AuditAuditors.Any(aa =>
                        aa.Auditor.FirstName.ToLower().Contains(text)
                        || aa.Auditor.MiddleName.ToLower().Contains(text)
                        || aa.Auditor.LastName.ToLower().Contains(text))
                    || e.AuditStandards.Any(ads =>
                        ads.Standard.Name.ToLower().Contains(text)
                        || ads.Standard.Description.ToLower().Contains(text)));
            }

            if (filters.StartDate.HasValue)
            {
                items = items.Where(e => e.EndDate >= filters.StartDate.Value);
            }

            if (filters.EndDate.HasValue)
            {
                items = items.Where(e => e.StartDate <= filters.EndDate.Value);
            }

            if (filters.Status != null && filters.Status != AuditStatusType.Nothing)
            {
                items = items.Where(e => e.Status == filters.Status);
            }
            else
            {
                if (filters.IncludeDeleted == null) filters.IncludeDeleted = false;
                items = (bool)filters.IncludeDeleted
                    ? items.Where(e => e.Status != AuditStatusType.Nothing)
                    : items.Where(e => e.Status != AuditStatusType.Nothing
                        && e.Status != AuditStatusType.Deleted);
            }

            // Order (ThenBy ID: paginación estable cuando hay empates)

            switch (filters.Order)
            {
                case AuditOrderType.Status:
                    items = items.OrderBy(e => e.Status).ThenBy(e => e.ID);
                    break;
                case AuditOrderType.DateDesc:
                    items = items.OrderByDescending(e => e.StartDate).ThenBy(e => e.ID);
                    break;
                case AuditOrderType.StatusDesc:
                    items = items.OrderByDescending(e => e.Status).ThenBy(e => e.ID);
                    break;
                case AuditOrderType.Date:
                default:
                    items = items.OrderBy(e => e.StartDate).ThenBy(e => e.ID);
                    break;
            }

            // Pagination (SQL)

            var pagedItems = PagedList<Audit>
                .Create(items, filters.PageNumber, filters.PageSize);
            await _repository.LoadListRelationsAsync(pagedItems);
            return pagedItems;
        } // Gets

        #region oldPagedList

        //public PagedList<Audit> Gets(AuditQueryFilters filters)
        //{
        //    var items = _repository.Gets();

        //    // Filters

        //    if (filters.OrganizationID != null && filters.OrganizationID != Guid.Empty)
        //    {
        //        items = items
        //            .Where(e => 
        //                e.OrganizationID == filters.OrganizationID
        //            );
        //    }

        //    if (filters.AuditCycleID != null && filters.AuditCycleID != Guid.Empty)
        //    {
        //        items = items
        //            .Where(e => e.AuditStandards
        //                .Where(asd => asd.AuditCycleID == filters.AuditCycleID)
        //                .Any()
        //            );
        //    }

        //    if (filters.AuditorID != null && filters.AuditorID != Guid.Empty)
        //    {
        //        items = items
        //            .Where(e => e.AuditAuditors != null && e.AuditAuditors
        //                .Where(aa => aa.AuditorID == filters.AuditorID)
        //                .Any()
        //            );
        //    }

        //    if (filters.StandardID != null && filters.StandardID != Guid.Empty)
        //    {
        //        items = items
        //            .Where(e => e.AuditStandards != null && e.AuditStandards
        //                .Where(ads => ads.AuditCycle != null && ads.AuditCycle.StandardID == filters.StandardID)
        //                .Any()
        //            );
        //    }

        //    if (!string.IsNullOrEmpty(filters.Text))
        //    {
        //        filters.Text = filters.Text.ToLower().Trim();
        //        items = items
        //            .Where(e =>
        //                (e.Description != null && e.Description.ToLower().Contains(filters.Text))
        //                || (e.AuditAuditors != null && e.AuditAuditors
        //                    .Where(aa => aa.Auditor != null &&
        //                        ((aa.Auditor.FirstName != null && aa.Auditor.FirstName.ToLower().Contains(filters.Text))
        //                        || (aa.Auditor.MiddleName != null && aa.Auditor.MiddleName.ToLower().Contains(filters.Text))
        //                        || (aa.Auditor.LastName != null && aa.Auditor.LastName.ToLower().Contains(filters.Text)))
        //                    ).Any())
        //                || (e.AuditStandards != null && e.AuditStandards
        //                    .Where(ads => ads.Standard != null && 
        //                        ((ads.Standard.Name != null && ads.Standard.Name.ToLower().Contains(filters.Text))
        //                        || (ads.Standard.Description != null && ads.Standard.Description.ToLower().Contains(filters.Text)))
        //                    ).Any())
        //            );
        //    }

        //    if (filters.StartDate != null)
        //    {
        //        items = items.Where(e => e.EndDate >= filters.StartDate);
        //    }

        //    if (filters.EndDate != null)
        //    {
        //        items = items
        //            .Where(e => e.StartDate <= filters.EndDate);
        //    }

        //    if (filters.Status != null && filters.Status != AuditStatusType.Nothing)
        //    {
        //        items = items.Where(e => e.Status == filters.Status);
        //    }
        //    else
        //    {
        //        if (filters.IncludeDeleted == null) filters.IncludeDeleted = false;
        //        items = (bool)filters.IncludeDeleted
        //            ? items.Where(e => e.Status != AuditStatusType.Nothing)
        //            : items.Where(e => e.Status != AuditStatusType.Nothing && e.Status != AuditStatusType.Deleted);
        //    }

        //    // Order

        //    switch (filters.Order)
        //    {
        //        case AuditOrderType.Date:
        //            items = items.OrderBy(e => e.StartDate);
        //            break;
        //        case AuditOrderType.Status:
        //            items = items.OrderBy(e => e.Status);
        //            break;
        //        case AuditOrderType.DateDesc:
        //            items = items.OrderByDescending(e => e.StartDate);
        //            break;
        //        case AuditOrderType.StatusDesc:
        //            items = items.OrderByDescending(e => e.Status);
        //            break;
        //        default:
        //            items = items.OrderBy(e => e.StartDate);
        //            break;
        //    }

        //    // Validar si están en ejecución para ponerlos InProcess o Finished
        //    // y agregar una nota

        //    var hasChanges = false;
        //    var noteRepository = new BaseRepository<Note>();

        //    foreach (var item in items)
        //    {
        //        // Agregando la última hora del día
        //        var endDate = item.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
        //        var hasInternalChanges = false; // para solo llamar una vez a .Update

        //        if (item.Status == AuditStatusType.Confirmed && 
        //            item.StartDate <= DateTime.UtcNow && endDate >= DateTime.UtcNow)
        //        {
        //            item.Status = AuditStatusType.InProcess;
        //            hasInternalChanges = true;
        //            hasChanges = true;
        //        }

        //        if ((item.Status == AuditStatusType.Confirmed || item.Status == AuditStatusType.InProcess) &&
        //            endDate < DateTime.UtcNow)
        //        {   
        //            item.Status = AuditStatusType.Finished;
        //            hasInternalChanges = true;
        //            hasChanges = true;
        //        }

        //        if (hasInternalChanges)
        //        {   
        //            var note = new Note
        //            {
        //                ID = Guid.NewGuid(),
        //                OwnerID = item.ID,
        //                Text = $"Status changed to {item.Status.ToString().ToUpper()}",
        //                UpdatedUser = "system",
        //                Created = DateTime.UtcNow,
        //                Updated = DateTime.UtcNow
        //            };
        //            noteRepository.Add(note);

        //            _repository.Update(item);
        //        }
        //    }

        //    if (hasChanges)
        //    {
        //        noteRepository.SaveChanges();
        //        _repository.SaveChanges();
        //    }   

        //    // Paging

        //    var pagedItems = PagedList<Audit>
        //        .Create(items, filters.PageNumber, filters.PageSize);

        //    return pagedItems;
        //} // Gets

        #endregion

        public async Task<Audit> GetAsync(Guid id)
        {
            var item = await _repository.GetAsync(id)
                ?? throw new BusinessException("Audit not found", HttpStatusCode.NotFound);

            var now = DateTime.UtcNow;

            if (IsPendingStatusChange(item, now))
                SyncStatus(new List<Audit> { item }, now);

            return item;
        } // GetAsync

        /// <summary>
        /// Metodo que devuelve un array de seis elementos int con el total de 
        /// auditorias en el mes correspondiente a la fecha recibida, cada una
        /// sumada en su status actual.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task<int[]> GetAuditsInMonthAsync(DateTime? value = null)
        {
            var thisValue = value ?? DateTime.UtcNow;
            var items = _repository.Gets();
            var startDate = new DateTime(thisValue.Year, thisValue.Month, 1);
            var endDate = startDate.AddMonths(1).AddSeconds(-1);

            items = items.Where(i => i.StartDate >= startDate && i.EndDate <= endDate);

            var audits = new int[] {
                items.Count(i => i.Status == AuditStatusType.Scheduled),
                items.Count(i => i.Status == AuditStatusType.Confirmed),
                items.Count(i => i.Status == AuditStatusType.InProcess),
                items.Count(i => i.Status == AuditStatusType.Finished),
                items.Count(i => i.Status == AuditStatusType.Completed),
                items.Count(i => i.Status == AuditStatusType.Closed)
            };

            return audits;
        } // GetAuditSummaryAsync

        public async Task<List<OrganizationStandard>> GetOrganizationStandardsForAuditsAsync(IEnumerable<Audit> audits)
        {
            if (audits == null)
                return new List<OrganizationStandard>();

            var ids = audits
                .Select(a => a.OrganizationID)
                .Distinct()
                .ToList();

            if (ids.Count == 0)
                return new List<OrganizationStandard>();

            using (var _organizationStandardRepository = new OrganizationStandardRepository())
            {
                return await _organizationStandardRepository.GetByOrganizationIDAsync(ids);
            }
        } // GetOrganizationStandardsForAuditsAsync

        public async Task<Audit> AddAsync(Audit item)
        {
            // Validations
            if (item.OrganizationID == null || item.OrganizationID == Guid.Empty)
                throw new BusinessException("Must first assign an organization");

            //var _auditCycleRepository = new AuditCycleRepository();
            //var auditCycle = await _auditCycleRepository.GetAsync(item.AuditCycleID)
            //    ?? throw new BusinessException("The audit cycle associated is not found");
            var _organizationRepository = new OrganizationRepository();
            var organization = await _organizationRepository.GetAsync(item.OrganizationID.Value)
                ?? throw new BusinessException("The organization associated is not found");

            // - Validar que el ciclo sea el activo o sea en el futuro

            // - Validar que se tenga la documentación del ciclo hasta Audit Programme
            // CheckMinimalAuditCycleDocumentation(auditCycle); // xBlaze 20250312: Deshabilitado hasta que se suba información pasada

            // Assigning values

            item.ID = Guid.NewGuid();
            item.Status = AuditStatusType.Nothing;
            item.Created = DateTime.UtcNow;
            item.Updated = DateTime.UtcNow;

            // Execute queries

            try {

                // Borrando carpetas de registros temporales
                var items = _repository.Gets()
                    .Where(e => e.UpdatedUser.ToUpper() == item.UpdatedUser.ToUpper().Trim()
                        && e.Status == AuditStatusType.Nothing);

                foreach (var i in items)
                { 
                    FileRepository.DeleteDirectory($"~/files/organizations/{i.OrganizationID}/Audits/{i.ID}");
                }

                await _repository.DeleteTmpByUserAsync(item.UpdatedUser);
                _repository.Add(item);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"AuditService.AddAsync: {ex.Message}");
            }

            return item;
        } // AddAsync

        public async Task<Audit> UpdateAsync(Audit item, string statusComments)
        {
            var foundItem = await _repository.GetAsync(item.ID)
                ?? throw new BusinessException("The record to update was not found");

            // Validations

            await ValidateAuditAsync(item, foundItem);

            // Assigning values

            var now = DateTime.UtcNow;
            var newStatus = item.Status != AuditStatusType.Nothing
                ? item.Status
                : foundItem.Status == AuditStatusType.Nothing
                    ? AuditStatusType.Scheduled
                    : foundItem.Status;

            if (newStatus != foundItem.Status) // El status cambió, registrar fecha
            {
                foundItem.StatusChangedDate = now;

                if (string.IsNullOrEmpty(statusComments))
                    throw new BusinessException("The comments for status change is required");

                _repository.AddStatusHistory(new AuditStatusHistory
                { 
                    ID = Guid.NewGuid(),
                    AuditID = item.ID,
                    OldStatus = foundItem.Status,
                    NewStatus = item.Status,
                    ChangedBy = item.UpdatedUser,
                    Comments = statusComments,
                    Status = StatusType.Active,
                    Created = now,
                    Updated = now,
                    UpdatedUser = item.UpdatedUser
                });
            }

            // foundItem.Description = item.Description;
            foundItem.StartDate = item.StartDate;
            foundItem.EndDate = item.EndDate;            
            foundItem.IsMultisite = item.IsMultisite;
            foundItem.HasNonConformities = item.HasNonConformities;
            foundItem.Days = item.Days;
            foundItem.IncludeSaturday = item.IncludeSaturday;
            foundItem.IncludeSunday = item.IncludeSunday;
            foundItem.ExtraInfo = item.ExtraInfo;
            foundItem.Status = newStatus;
            foundItem.Updated = now;
            foundItem.UpdatedUser = item.UpdatedUser;

            // Execute queries

            try
            {
                //_repository.Update(foundItem);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"AuditService.UpdateAsync: {ex.Message}",
                    HttpStatusCode.InternalServerError, ex);
            }

            return foundItem;
        } // UpdateAsync

        public async Task DeleteAsync(Audit item)
        {
            var foundItem = await _repository.GetAsync(item.ID)
                ?? throw new BusinessException("The record to delete was not found");

            if (foundItem.Status == AuditStatusType.Deleted)
            {
                var fileDirectory = $"~/files/organizations/{foundItem.OrganizationID}/Audits/{foundItem.ID}";
                FileRepository.DeleteDirectory(fileDirectory);

                _repository.Delete(foundItem);
            }
            else
            {
                foundItem.Status = foundItem.Status < AuditStatusType.Canceled
                    ? AuditStatusType.Canceled
                    : AuditStatusType.Deleted;
                foundItem.Updated = DateTime.UtcNow;
                foundItem.UpdatedUser = item.UpdatedUser;

                //_repository.Update(foundItem);
            }

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"AuditService.DeleteAsync: {ex.Message}");
            }
        } // DeleteAsync

        public async Task<bool> HasAuditorAnAudit(
            Guid auditorID, 
            DateTime startDate, 
            DateTime endDate, 
            Guid? auditExceptionID)
        {
            return await _repository.HasAuditorAnAudit(
                auditorID, 
                startDate, 
                endDate, 
                auditExceptionID);
        } // HasAuditorAnAudit

        public async Task<bool> IsAnyStandardStepAuditInAuditCycle(
            Guid auditCycleID,
            Guid standardID,
            AuditStepType step,
            Guid? auditExceptionID)
        {
            return await _repository.IsAnyStandardStepAuditInAuditCycle(
                auditCycleID,
                standardID,
                step,
                auditExceptionID);
        } // IsAnyEqualStandardStepAuditInAuditCycle

        public Audit GetNextAudit(
            Guid? ownerID,
            DateTime? initialDate,
            AuditNextAuditOwnerType owner)
        {
            return _repository.GetNextAudit(ownerID, initialDate, owner);
        } // GetNextAuditAsync

        #region SITES

        public async Task AddSiteAsync(Guid id, Guid siteID)
        {
            var audit = await _repository.GetWithSitesAsync(id)
                ?? throw new BusinessException(
                    "The audit to add a site was not found", HttpStatusCode.NotFound);

            if (audit.Sites.Any(s => s.ID == siteID))
                throw new BusinessException("The audit already has the site related.");

            var site = await _repository.GetSiteAsync(siteID)
                ?? throw new BusinessException(
                    "The site you are trying to relate to the audit was not found.", HttpStatusCode.NotFound);

            if (site.Status != StatusType.Active)
                throw new BusinessException("The site you are trying to relate to the audit is not active.");

            audit.Sites.Add(site);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"AuditService.AddSiteAsync: {ex.Message}");
            }
        } // AddSiteAsync

        public async Task DelSiteAsync(Guid id, Guid siteID)
        {
            var audit = await _repository.GetWithSitesAsync(id)
                ?? throw new BusinessException(
                    "The audit to delete a site was not found", HttpStatusCode.NotFound);

            var site = audit.Sites.FirstOrDefault(s => s.ID == siteID)
                ?? throw new BusinessException(
                    "The site is not related to the audit", HttpStatusCode.NotFound);

            if (site.Type == SiteType.Main)
                throw new BusinessException(
                    "The main site cannot be removed");

            audit.Sites.Remove(site);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"AuditService.DelSiteAsync: {ex.Message}");
            }
        } // DelSiteAsync

        #endregion // SITES

        #region PRIVATE

        private async Task ValidateAuditAsync(Audit newItem, Audit currentItem)
        {
            // ----------------------------------------------------------------
            // - Que la auditoria no se translapen con otra
            //   auditoria del mismo ciclo, del mismo paso y en el mismo sitio
            // - YA - Validar que los auditores no estén programados en otra
            //   auditoria en la misma fecha
            // - Si va a cambiar de Status,
            //   validar que tenga la información completa requerida por el Status nuevo como:
            //   - Standars activos
            //   - Auditores activos y con el Standard correcto 
            // - Al cambiar al STATUS Confirmed, validar que tenga:
            //   - Auditores asignados y 'activos'
            //   - Standards asociados 'activos'
            //   - Sites asignados 'activos' y al menos el sitio principal (ver si hay excepcion
            //     cuando es Auditoria Especial)

            if (newItem.StartDate > newItem.EndDate)
                throw new BusinessException("The start date must be less than the end date");

            // Si cambió el status
            


            // NOTE: Esta validación queda en espera de mejora pues si se puede
            // programar una auditoria en el mismo ciclo y paso, pero no se puede
            // que sea del mismo sitio, parte que no se ha implementado aun. -xB 20250430
            // ACTUALIZACION: Creo que con validar si es multisitio ya es suficiente

            // #CHANGE_CYCLES: Evaluar esta validación una vez se implementen los cambios -xB 20251205
            //if (!(newItem.IsMultisite.HasValue && newItem.IsMultisite.Value))
            //{
            //    var isAnyAuditStandardStepProgrammed = false;

            //    foreach (var auditStandard in currentItem.AuditStandards
            //        .Where(aus => aus.Status == StatusType.Active))
            //    {
            //        if (await _repository.IsAnyStandardStepAuditInAuditCycle(
            //            currentItem.AuditCycleID,
            //            auditStandard.StandardID ?? Guid.Empty,
            //            auditStandard.Step ?? AuditStepType.Nothing,
            //            currentItem.ID))
            //        {
            //            isAnyAuditStandardStepProgrammed = true;
            //            break;
            //        }
            //    }
            //    if (isAnyAuditStandardStepProgrammed)
            //        throw new BusinessException("At last one standard step is already programmed in another audit");
            //} // IsMultisite

            var isAuditorBusy = false;

            foreach (var auditAuditor in currentItem.AuditAuditors
                .Where(aa => aa.Status == StatusType.Active))
            {
                if (await _repository.HasAuditorAnAudit(
                    auditAuditor.AuditorID ?? Guid.Empty, 
                    newItem.StartDate ?? DateTime.MinValue, 
                    newItem.EndDate ?? DateTime.MinValue, 
                    newItem.ID))
                {
                    isAuditorBusy = true;
                    break;
                }
            }
            if (isAuditorBusy)
                throw new BusinessException("At least one auditor is assigned to another audit event");

        } // ValidateAudit

        ////TODO: Ver como aplicar este funcionamiento, considerando que un Audit para validar
        ////viene sin colecciones
        //public async Task<bool> HasAuditorConflictAsync(
        //    IEnumerable<Guid> auditorIDs, 
        //    DateTime startDate, DateTime endDate, 
        //    Guid excludeAuditID)
        //{
        //    var _auditAuditorRepository = new AuditAuditorRepository();
        //    var ids = auditorIDs.ToList();

        //    return await _auditAuditorRepository.Gets()
        //        .AnyAsync(aa => ids.Contains(aa.AuditorID)
        //            && aa.AuditID != excludeAuditID
        //            && aa.Audit.StartDate <= endDate
        //            && aa.Audit.EndDate >= startDate
        //            && aa.Audit.Status == StatusType.Active);
        //} // HasAuditorConflictAsync

        //private void CheckMinimalAuditCycleDocumentation(AuditCycle auditCycle)
        //{
        //    if (auditCycle.AuditCycleDocuments == null || auditCycle.AuditCycleDocuments.Count == 0)
        //        throw new BusinessException("The audit cycle don't have any document");

        //    bool haveAppForm = false;
        //    bool haveADC = false;
        //    bool haveProposal = false;
        //    bool haveContract = false;
        //    bool haveAuditProgramme = false;

        //    haveAppForm = auditCycle.AuditCycleDocuments
        //        .Where(acd =>
        //            acd.DocumentType == AuditCycleDocumentType.AppForm
        //            && acd.Status == StatusType.Active)
        //        .Any();

        //    haveADC = auditCycle.AuditCycleDocuments
        //        .Where(acd =>
        //            acd.DocumentType == AuditCycleDocumentType.ADC
        //            && acd.Status == StatusType.Active)
        //        .Any();

        //    haveProposal = auditCycle.AuditCycleDocuments
        //        .Where(acd =>
        //            acd.DocumentType == AuditCycleDocumentType.Proposal
        //            && acd.Status == StatusType.Active)
        //        .Any();

        //    haveContract = auditCycle.AuditCycleDocuments
        //        .Where(acd =>
        //            acd.DocumentType == AuditCycleDocumentType.Contract
        //            && acd.Status == StatusType.Active)
        //        .Any();

        //    haveAuditProgramme = auditCycle.AuditCycleDocuments
        //        .Where(acd =>
        //            acd.DocumentType == AuditCycleDocumentType.AuditProgramme
        //            && acd.Status == StatusType.Active)
        //        .Any();

        //    if (!haveAppForm 
        //        || !haveADC 
        //        || !haveProposal 
        //        || !haveContract 
        //        || !haveAuditProgramme
        //    )
        //        throw new BusinessException("Must have at last a App form, an ADC, a Proposal, a Contract and a Confirmation Letter active document");

        //} // CheckMinimalAuditCycleDocumentation

        // Confirmed -> InProcess -> Finished según fechas (para el listado)
        private void SyncStatusByDate()
        {
            var now = DateTime.UtcNow;
            var pending = _repository.GetPendingStatusChange(now);

            SyncStatus(pending, now);
        } // SyncStatusByDate

        // Misma regla que AuditRepository.GetPendingStatusChange, para un solo Audit en memoria
        private static bool IsPendingStatusChange(Audit item, DateTime now)
        {
            if (!item.EndDate.HasValue)
                return false;

            var today = now.Date;
            var endDay = item.EndDate.Value.Date;

            var shouldStart = item.Status == AuditStatusType.Confirmed
                && item.StartDate.HasValue
                && item.StartDate.Value <= now
                && endDay >= today;

            var shouldFinish = (item.Status == AuditStatusType.Confirmed
                    || item.Status == AuditStatusType.InProcess)
                && endDay < today;

            return shouldStart || shouldFinish;
        } // IsPendingStatusChange

        // Los logs llevan la fecha simulada (inicio 00:00:00, fin 23:59:59);
        // Updated conserva la hora real del cambio.
        private void SyncStatus(List<Audit> pending, DateTime now)
        {
            if (pending.Count == 0)
                return;

            var histories = new List<AuditStatusHistory>();
            var notes = new List<Note>();

            foreach (var item in pending)
            {
                var oldStatus = item.Status;
                var endDay = item.EndDate.Value.Date;
                var startDay = item.StartDate?.Date ?? endDay;   // StartDate es nullable en BDD
                var finished = endDay < now.Date;

                var finalStatus = finished ? AuditStatusType.Finished : AuditStatusType.InProcess;
                var finalDate = finished ? endDay.AddDays(1).AddSeconds(-1) : startDay;

                var from = oldStatus;

                // Paso intermedio omitido: nunca se sincronizó mientras estuvo en proceso
                if (oldStatus == AuditStatusType.Confirmed && finished)
                {
                    AddStatusLog(histories, notes, item.ID, from, AuditStatusType.InProcess, startDay, now);
                    from = AuditStatusType.InProcess;
                }

                AddStatusLog(histories, notes, item.ID, from, finalStatus, finalDate, now);

                item.Status = finalStatus;
                item.StatusChangedDate = finalDate;
                item.Updated = now;
                item.UpdatedUser = "system";
            }

            try
            {
                _repository.AddStatusChangeLogs(histories, notes);
                _repository.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Otra petición ya sincronizó estos Audits; su transacción hizo el trabajo.
            }
        } // SyncStatus

        private static void AddStatusLog(
            List<AuditStatusHistory> histories,
            List<Note> notes,
            Guid auditID,
            AuditStatusType oldStatus,
            AuditStatusType newStatus,
            DateTime changeDate,
            DateTime now)
        {
            var text = $"Status changed to {newStatus.ToString().ToUpper()}";

            histories.Add(new AuditStatusHistory
            {
                ID = Guid.NewGuid(),
                AuditID = auditID,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedBy = "system",
                Comments = text,
                Status = StatusType.Active,
                UpdatedUser = "system",
                Created = changeDate,
                Updated = now
            });

            notes.Add(new Note
            {
                ID = Guid.NewGuid(),
                OwnerID = auditID,
                Text = text,
                Status = StatusType.Active,
                UpdatedUser = "system",
                Created = changeDate,
                Updated = now
            });
        } // AddStatusLog

        #endregion
    }
}