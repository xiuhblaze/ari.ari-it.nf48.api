using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class OrganizationMapper
    {
        public static OrganizationSummaryDto ToSummaryDto(this Organization item)
        {
            return new OrganizationSummaryDto
            {
                ID = item.ID,
                Folio = item.Folio,
                Name = item.Name,
                LogoFile = item.LogoFile,
                FolderFolio = item.FolderFolio,
                Status = item.Status
            };
        } // ToSummaryDto


    }
}