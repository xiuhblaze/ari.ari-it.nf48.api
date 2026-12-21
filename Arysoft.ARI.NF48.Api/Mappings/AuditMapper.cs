using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class AuditMapper
    {
        public static AuditSummaryDto ToSummaryDto(this Audit item)
        {
            return new AuditSummaryDto
            {
                ID = item.ID,
                OrganizationName = item.Organization?.Name ?? string.Empty,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                Status = item.Status,
                HasAlerts = false
            };
        } // ToSummaryDto
        //public static AuditSummaryDto ToSummaryDto(
        //    this Audit item,
        //    IEnumerable<OrganizationStandard> organizationStandards)
        //{
        //    return new AuditSummaryDto
        //    { 
        //        ID = item.ID,
        //        OrganizationName = item.Organization?.Name ?? string.Empty,
        //        StartDate = item.StartDate,
        //        EndDate = item.EndDate,
        //        Status = item.Status,
        //        Standards = item.AuditStandards != null
        //            ? item.AuditStandards.Select(x => {
        //                var organizationStandard = organizationStandards
        //                    .Where(os => os.StandardID == x.StandardID)
        //                    .FirstOrDefault();
        //                return x.ToSummaryDto(organizationStandard.Status);
        //            }).ToList()
        //            : new List<AuditStandardSummaryDto>(),
        //        Auditors = item.AuditAuditors != null 
        //            ? item.AuditAuditors.Select(x =>
        //            {
        //                var standardNames = x.AuditStandards
        //                    .Where(ads => ads.Status == StatusType.Active)
        //                    .Select(ads => ads.Standard?.Name ?? string.Empty)
        //                    .ToList();
        //                return x.ToSummary(standardNames ?? new List<string>());
        //            }).ToList() 
        //            : new List<AuditAuditorSummaryDto>(),
        //        HasAlerts = false
        //    };
        //} // ToSummaryDto

        public static AuditListDto ToListDto(
            this Audit item,
            IEnumerable<OrganizationStandard> organizationStandards)
        {
            return new AuditListDto
            {
                ID = item.ID,
                OrganizationID = item.OrganizationID,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                IsMultisite = item.IsMultisite,
                HasNonConformities = item.HasNonConformities,
                Days = item.Days,
                IncludeSaturday = item.IncludeSaturday,
                IncludeSunday = item.IncludeSunday,
                StatusChangedDate = item.StatusChangedDate,
                ExtraInfo = item.ExtraInfo,
                Status = item.Status,
                OrganizationName = item.Organization?.Name ?? string.Empty,
                DocumentsCount = item.AuditDocuments != null
                    ? item.AuditDocuments.Where(ad =>
                        ad.Status != StatusType.Nothing
                        && ad.Status != StatusType.Deleted)
                        .Count()
                    : 0,
                NotesCount = item.Notes != null
                    ? item.Notes.Where(n =>
                        n.Status != StatusType.Nothing
                        && n.Status != StatusType.Deleted)
                        .Count()
                    : 0,
                Auditors = item.AuditAuditors != null
                    ? item.AuditAuditors.Select(x =>
                    {
                        var standardNames = x.AuditStandards
                            .Where(ads => ads.Status >= StatusType.Active && ads.Status <= StatusType.Inactive)
                            .Select(ads => ads.Standard?.Name ?? string.Empty)
                            .ToList();
                        return x.ToSummary(standardNames ?? new List<string>());
                    }).ToList()
                    : new List<AuditAuditorSummaryDto>(),
                Standards = item.AuditStandards != null
                    ? item.AuditStandards
                        .Where(i => i.Status >= StatusType.Active && i.Status <= StatusType.Inactive)
                        .Select(x =>
                        {
                            var organizationStandard = organizationStandards
                                .Where(os => os.StandardID == x.StandardID)
                                .FirstOrDefault();
                            return x.ToSummaryDto(organizationStandard?.Status ?? StatusType.Nothing);
                        }).ToList()
                    : new List<AuditStandardSummaryDto>(),
                SitesCount = item.Sites != null
                    ? item.Sites.Where(s =>
                        s.Status != StatusType.Nothing
                        && s.Status != StatusType.Deleted)
                        .Count()
                    : 0,
            };
        } // ToListDto

        public static AuditDetailDto ToDetailDto(
            this Audit item,
            IEnumerable<OrganizationStandard> organizationStandards)
        {
            return new AuditDetailDto()
            {
                ID = item.ID,
                OrganizationID = item.OrganizationID,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                IsMultisite = item.IsMultisite,
                HasNonConformities = item.HasNonConformities,
                Days = item.Days,
                IncludeSaturday = item.IncludeSaturday,
                IncludeSunday = item.IncludeSunday,
                StatusChangedDate = item.StatusChangedDate,
                ExtraInfo = item.ExtraInfo,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser,
                Organization = item.Organization != null
                    ? OrganizationMapping.OrganizationToSummaryDto(item.Organization)
                    : null,
                Auditors = item.AuditAuditors != null
                    ? item.AuditAuditors.Select(x =>
                    {
                        var standardNames = x.AuditStandards
                            .Where(ads => ads.Status == StatusType.Active
                                || ads.Status == StatusType.Inactive)
                            .Select(ads => ads.Standard?.Name ?? string.Empty)
                            .ToList();
                        return x.ToSummary(standardNames ?? new List<string>());
                    }).ToList()
                    : null,
                Documents = item.AuditDocuments?
                    .Select(i => i.ToSummaryDto()).ToList(),
                Standards = item.AuditStandards != null
                    ? item.AuditStandards.Select(x => {
                        var organizationStandard = organizationStandards
                            .Where(os => os.StandardID == x.StandardID)
                            .FirstOrDefault();
                        return x.ToListDto(organizationStandard?.Status ?? StatusType.Nothing);
                    }).ToList()
                    : null,
                StatusHistory = item.AuditStatusHistories?
                    .Select(i => i.ToSummaryDto()).ToList(),
                Sites = item.Sites != null
                    ? SiteMapping.SiteToListDto(item.Sites.Where(s =>
                        s.Status != StatusType.Nothing
                        && s.Status != StatusType.Deleted))
                    : null,
                Notes = item.Notes?.Select(n => n.ToDetailDto()).ToList()
            };
        } // ToDetailDto

        public static Audit ToAudit(this AuditCreateDto itemDto)
        {
            return new Audit {
                OrganizationID = itemDto.OrganizationID,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToAudit

        public static Audit ToAudit(this AuditUpdateDto itemDto)
        {
            return new Audit { 
                ID = itemDto.ID,
                StartDate = itemDto.StartDate,
                EndDate = itemDto.EndDate,
                IsMultisite = itemDto.IsMultisite,
                HasNonConformities = itemDto.HasNonConformities,
                Days = itemDto.Days,
                IncludeSaturday = itemDto.IncludeSaturday,
                IncludeSunday = itemDto.IncludeSunday,
                ExtraInfo = itemDto.ExtraInfo,
                Status = itemDto.Status,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToAudit

        public static Audit ToAudit(this AuditDeleteDto itemDto)
        {
            return new Audit
            { 
                ID = itemDto.ID,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToAudit

    } // AuditMapper
}