using Arysoft.ARI.NF48.Api.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arysoft.ARI.NF48.Api.Repositories
{
    public class OrganizationStandardRepository : BaseRepository<OrganizationStandard>
    {
        public override IQueryable<OrganizationStandard> Query()
        {
            return base.Query()
                .Include(os => os.Organization)
                .Include(os => os.Standard);
        } // Query

        public async Task<bool> ExistStandardAsync(Guid OrganizationID, Guid StandardID, Guid OrganizationStandardExceptionID)
        {
            return await _model
                .Where(m => m.OrganizationID == OrganizationID
                    && m.StandardID == StandardID
                    && m.ID != OrganizationStandardExceptionID)
                .AnyAsync();
        } // ExistStandardAsync

        public async Task<OrganizationStandard> GetByOrganizationAndStandardAsync(
            Guid OrganizationID,
            Guid StandardID)
        {
            return await _model
                .Where(m => m.OrganizationID == OrganizationID
                    && m.StandardID == StandardID)
                .FirstOrDefaultAsync();
        } // GetByOrganizationAndStandardAsync

        public async Task<List<OrganizationStandard>> 
            GetByOrganizationIDAsync(IList<Guid?> organizationIDs)
        {
            var result = new List<OrganizationStandard>();

            if (organizationIDs == null || organizationIDs.Count == 0)
                return result;

            result = await _model
                .Where(os => organizationIDs.Contains(os.OrganizationID))
                .ToListAsync();

            return result;
        } // GetByOrganizationIDAsync
    }
}