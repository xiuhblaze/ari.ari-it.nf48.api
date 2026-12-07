using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class OrganizationStandardMapper
    {
        public static OrganizationStandardSummaryDto ToSummaryDto(this OrganizationStandard item)
        {
            string _standardName = string.Empty;
            StandardBaseType _standardBase = StandardBaseType.Nothing;
            StatusType _standardStatus = StatusType.Nothing;

            if (item.Standard != null)
            { 
                _standardName = item.Standard.Name;
                _standardBase = item.Standard.StandardBase ?? StandardBaseType.Nothing;
                _standardStatus = item.Standard.Status;
            }

            return new OrganizationStandardSummaryDto
            { 
                ID = item.ID,
                OrganizationName = item.Organization != null
                    ? item.Organization.Name
                    : string.Empty,
                StandardName = _standardName,
                StandardBase = _standardBase,
                StandardStatus = _standardStatus
            };
        } // ToSummaryDto
    }
}