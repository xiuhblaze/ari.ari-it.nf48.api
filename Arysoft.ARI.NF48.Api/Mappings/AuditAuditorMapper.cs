using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using System.Collections.Generic;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class AuditAuditorMapper
    {
        public static AuditAuditorSummaryDto ToSummary(
            this AuditAuditor item,
            IEnumerable<string> standardNames)
        {
            return new AuditAuditorSummaryDto
            {
                ID = item.ID,
                AuditorName = item.Auditor != null
                    ? Tools.Strings.FullName(item.Auditor.FirstName, item.Auditor.MiddleName, item.Auditor.LastName)
                    : string.Empty,
                IsLeader = item.IsLeader,
                IsWitness = item.IsWitness,
                Status = item.Status,
                StandardsNames = standardNames
            };
        } //ToSummary

        public static AuditAuditor ToAuditAuditor(this AuditAuditorDeleteDto itemDto)
        {
            return new AuditAuditor
            {
                ID = itemDto.ID,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToAuditAuditor

    } // AuditAuditorMapper
}