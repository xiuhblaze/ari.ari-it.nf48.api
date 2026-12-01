using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Arysoft.ARI.NF48.Api.Repositories
{
    public class StandardRepository : BaseRepository<Standard>
    {
        public override async Task<Standard> GetAsync(Guid id, bool asNoTracking = false)
        {
            var query = _model;

            if (asNoTracking)
                return await query.AsNoTracking().FirstOrDefaultAsync(s => s.ID == id);

            var item = await query.FirstOrDefaultAsync(s => s.ID == id);
            if (item == null) return null;

            //var entry = _context.Entry(item);
            //await entry.Collection(s => s.AuditorStandards).LoadAsync();
            //await entry.Collection(s => s.OrganizationStandards).LoadAsync();
            await LoadCollectionAsync(item, s => s.AuditorStandards);
            await LoadCollectionAsync(item, s => s.OrganizationStandards);

            return item;
        } // GetAsync

        public async Task LoadListRelationsAsync(IList<Standard> items)
        {
            if (items == null || items.Count == 0) return;

            var ids = items.Select(i => i.ID).ToList();

            await _context.Set<AuditorStandard>()
                .Where(i => ids.Contains(i.StandardID ?? Guid.Empty))
                .Include(i => i.Auditor)
                .LoadAsync();
            await _context.Set<OrganizationStandard>()
                .Where(i => ids.Contains(i.StandardID ?? Guid.Empty))
                .Include(i => i.Organization)
                .LoadAsync();

        } // LoadListRelationsAsync

        public async Task<bool> ExistNameAsync(string name, Guid exceptionID)
        {
            return await _model
                .Where(m => 
                    m.Name.ToUpper() == name.ToUpper().Trim()
                    && m.ID != exceptionID
                ).AnyAsync();
        } // ExistNameAsync

        /// <summary>
        /// Verifica si el estandar tiene alguna asociacion
        /// (Organizaciones, Auditores, AppForms, AuditCycles, Audits,
        /// Documents, RiskLevels, Auditor documents, etc)
        /// - Creo que con los básicos es suficiente
        /// </summary>
        /// <param name="standardID">ID del standard a validar</param>
        /// <returns></returns>
        public async Task<bool> IsAnyAssociationAsync(Guid standardID)
        {
            if (await _context.Set<StandardTemplate>()
                .Where(st => st.StandardID == standardID
                    && st.Status != StatusType.Nothing)
                .AnyAsync()) return true;

            if (await _context.Set<OrganizationStandard>()
                .Where(st => st.StandardID == standardID
                    && st.Status != StatusType.Nothing)
                .AnyAsync()) return true;

            if (await _context.Set<AuditorStandard>()
                .Where(st => st.StandardID == standardID
                    && st.Status != StatusType.Nothing)
                .AnyAsync()) return true;

            if (await _context.Set<AuditStandard>()
                .Where(st => st.StandardID == standardID
                    && st.Status != StatusType.Nothing)
                .AnyAsync()) return true;

            return false;
        } // IsAnyAssociationAsync

        // StandardRepository
        public async Task<Dictionary<Guid, int>> CountOrganizationsByStandardAsync(List<Guid> standardIDs)
        {
            return await _context.Set<OrganizationStandard>()
                .Where(os => os.StandardID != null
                    && standardIDs.Contains(os.StandardID.Value)
                    && os.Status != StatusType.Deleted)
                .GroupBy(os => os.StandardID.Value)
                .Select(g => new { ID = g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.ID, x => x.Total);
        } // CountOrganizationsByStandardAsync
    }
}