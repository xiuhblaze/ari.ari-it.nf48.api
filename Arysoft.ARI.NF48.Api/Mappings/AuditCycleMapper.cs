using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class AuditCycleMapper
    {
        public static AuditCycleSummaryDto ToSummaryDto(this AuditCycle item)
        {
            return new AuditCycleSummaryDto
            { 
                ID = item.ID,
                Name = item.Name,
                CycleType = item.CycleType,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                Status = item.Status
            };
        } //  ToSummaryDto

        public static AuditCycleListDto ToListDto(this AuditCycle item,
            StatusType organizationStandardStatus)
        {
            return new AuditCycleListDto
            { 
                ID = item.ID,
                OrganizationID = item.OrganizationID,
                StandardID = item.StandardID,
                Name = item.Name,
                CycleType = item.CycleType,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                Status = item.Status,
                OrganizationName = item.Organization?.Name,
                OrganizationStandardStatus = organizationStandardStatus,
                StandardName = item.Standard?.Name,
                StandardStatus = item.Standard?.Status,
            };
        } // ToListDto
    } // AuditCycleMapper
}