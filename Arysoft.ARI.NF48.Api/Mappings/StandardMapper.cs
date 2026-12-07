using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using System.Linq;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class StandardMapper
    {
        public static StandardSummaryDto ToSummaryDto(this Standard item)
        {
            return new StandardSummaryDto
            {
                ID = item.ID,
                Name = item.Name,
                Description = item.Description,
                StandardBase = item.StandardBase,
                Status = item.Status
            };
        } // ToSummaryDto

        public static StandardListDto ToListDto(this Standard item)
        {
            return new StandardListDto
            {
                ID = item.ID,
                Name = item.Name,
                Description = item.Description,
                StandardBase = item.StandardBase,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser,
                AuditorsCount = item.AuditorStandards != null
                    ? item.AuditorStandards
                        .Where(aus => aus.Status == StatusType.Active).Count()
                    : 0,
                OrganizationsCount = item.OrganizationStandards != null
                    ? item.OrganizationStandards
                        .Where(os => os.Status == StatusType.Active).Count()
                    : 0,
            };
        } // ToListDto

        public static StandardDetailDto ToDetailDto(this Standard item)
        {
            return new StandardDetailDto
            {
                ID = item.ID,
                Name = item.Name,
                Description = item.Description,
                StandardBase = item.StandardBase,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser,
                Auditors = item.AuditorStandards != null
                    ? AuditorStandardMapping.AuditorStandardToListDto(item.AuditorStandards
                        .Where(aus => aus.Status >= StatusType.Nothing)).ToList()
                    : null,
                Organizations = item.OrganizationStandards.Select(os => os.ToSummaryDto()).ToList()
            };

            // TODO: Falta incluir OrganizationStandards pero como OrganizationStandardSummary

        } // ToDetailDto

        public static Standard ToStandard(this StandardCreateDto itemDto)
        {
            return new Standard
            {
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToStandard

        public static Standard ToStandard(this StandardUpdateDto itemDto)
        {
            return new Standard
            {
                ID = itemDto.ID,
                Name = itemDto.Name,
                Description = itemDto.Description,
                StandardBase = itemDto.StandardBase,
                Status = itemDto.Status,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToStandard

        public static Standard ToStandard(this StandardDeleteDto itemDto)
        {
            return new Standard
            {
                ID = itemDto.ID,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToStandard

    } // StandardMapper
}