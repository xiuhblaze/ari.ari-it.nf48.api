using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class AuditStandardMapper
    {
        public static AuditStandardSummaryDto ToSummaryDto(
            this AuditStandard item)
        {
            return new AuditStandardSummaryDto
            { 
                ID = item.ID,
                StandardName = item.Standard != null
                    ? item.Standard.Name
                    : string.Empty,
                AuditCycleName = item.AuditCycle != null
                    ? item.AuditCycle.Name
                    : string.Empty,
                Step = item.Step,
                StandardStatus = item.Standard != null
                    ? item.Standard.Status
                    : StatusType.Nothing,
                Status = item.Status
            };
        } // ToSummaryDto

        public static AuditStandardSummaryDto ToSummaryDto(
            this AuditStandard item, StatusType organizationStandardStatus)
        {
            return new AuditStandardSummaryDto
            {
                ID = item.ID,
                StandardName = item.Standard != null
                    ? item.Standard.Name
                    : string.Empty,
                AuditCycleName = item.AuditCycle != null
                    ? item.AuditCycle.Name
                    : string.Empty,
                Step = item.Step,
                StandardStatus = item.Standard != null
                    ? item.Standard.Status
                    : StatusType.Nothing,
                OrganizationStandardStatus = organizationStandardStatus,
                Status = item.Status
            };
        } // ToSummaryDto

        public static AuditStandardListDto ToListDto(
            this AuditStandard item,
            StatusType organizationStandardStatus)
        {
            return new AuditStandardListDto
            {
                ID = item.ID,
                AuditCycleID = item.AuditCycleID,
                AuditID = item.AuditID,
                StandardID = item.StandardID,
                Step = item.Step,
                ExtraInfo = item.ExtraInfo,
                Status = item.Status,
                AuditCycleName = item.AuditCycle != null
                    ? item.AuditCycle.Name
                    : string.Empty,
                AuditCycleType = item.AuditCycle != null && item.AuditCycle.CycleType.HasValue
                    ? item.AuditCycle.CycleType.Value
                    : AuditCycleType.Nothing,
                StandardName = item.Standard != null
                    ? item.Standard.Name
                    : string.Empty,
                StandardBase = item.Standard != null
                    ? item.Standard.StandardBase ?? StandardBaseType.Nothing
                    : StandardBaseType.Nothing,
                StandardStatus = item.Standard != null
                    ? item.Standard.Status
                    : StatusType.Nothing,
                OrganizationStandardStatus = organizationStandardStatus
            };
        } // ToListDto

        public static AuditStandardDetailDto ToDetailDto(
            this AuditStandard item,
            StatusType organizationStandardStatus)
        {
            return new AuditStandardDetailDto
            {
                ID = item.ID,
                AuditCycleID = item.AuditCycleID,
                AuditID = item.AuditID,
                StandardID = item.StandardID,
                Step = item.Step,
                ExtraInfo = item.ExtraInfo,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser,

                AuditCycle = item.AuditCycle?.ToSummaryDto(),
                Audit = item.Audit?.ToSummaryDto(),
                Standard = item.Standard?.ToSummaryDto(),
                OrganizationStandardStatus = organizationStandardStatus,

                Auditors = item.AuditAuditors?.Select(aa => {
                        var standardNames = aa.AuditStandards
                            .Where(ads => ads.Status == StatusType.Active
                                || ads.Status == StatusType.Inactive)
                            .Select(ads => ads.Standard?.Name ?? string.Empty)
                            .ToList();
                        return aa.ToSummary(standardNames ?? new List<string>());
                    }).ToList(),
                Documents = item.AuditDocuments?
                    .Select(ad => ad.ToSummaryDto())
                    .ToList(),
            };
        } // ToDetailDto

    }
}