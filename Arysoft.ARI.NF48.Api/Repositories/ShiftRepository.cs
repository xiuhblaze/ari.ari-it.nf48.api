using Arysoft.ARI.NF48.Api.Models;
using System.Data.Entity;
using System.Linq;

namespace Arysoft.ARI.NF48.Api.Repositories
{
    public class ShiftRepository : BaseRepository<Shift>
    {
        public override IQueryable<Shift> Query()
        {
            return base.Query()
                .Include(s => s.Site)
                .Include(s => s.Notes);
        } // Query
    }
}