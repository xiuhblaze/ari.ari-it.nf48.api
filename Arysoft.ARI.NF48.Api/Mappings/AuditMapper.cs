using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class AuditMapper
    {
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
                AuditorsCount = item.AuditAuditors != null
                    ? item.AuditAuditors.Where(aa =>
                        aa.Status != StatusType.Nothing
                        && aa.Status != StatusType.Deleted)
                        .Count()
                    : 0,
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
                    ? AuditAuditorMapping.AuditAuditorToListDto(item.AuditAuditors.Where(aa =>
                        aa.Status != StatusType.Nothing
                        && aa.Status != StatusType.Deleted))
                    : null,
                SitesCount = item.Sites != null
                    ? item.Sites.Where(s =>
                        s.Status != StatusType.Nothing
                        && s.Status != StatusType.Deleted)
                        .Count()
                    : 0,
            };
        } // ToListDto
    }
}