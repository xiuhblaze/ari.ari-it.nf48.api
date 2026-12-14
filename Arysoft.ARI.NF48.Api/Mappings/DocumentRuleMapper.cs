using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class DocumentRuleMapper
    {
        public static DocumentRuleSummaryDto ToSummaryDto(this DocumentRule item)
        {
            return new DocumentRuleSummaryDto
            { 
                ID = item.ID,
                Description = item.Description,
                DocumentOwnerType = item.DocumentOwnerType,
                AuditCycleDocumentType = item.AuditCycleDocumentType,
                AuditDocumentType = item.AuditDocumentType,
                WarningDays = item.WarningDays,
                CriticalDays = item.CriticalDays,
                IsRequired = item.IsRequired,
                Status = item.Status
            };
        } // ToSummaryDto

        public static DocumentRuleDetailDto ToDetailDto(this DocumentRule item)
        {
            return new DocumentRuleDetailDto
            {
                ID = item.ID,
                Description = item.Description,
                DocumentOwnerType = item.DocumentOwnerType,
                AuditCycleDocumentType = item.AuditCycleDocumentType,
                AuditDocumentType = item.AuditDocumentType,
                WarningDays = item.WarningDays,
                CriticalDays = item.CriticalDays,
                IsRequired = item.IsRequired,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser
            };
        } // ToDetailDto

        public static DocumentRule ToDocumentRule(this DocumentRuleCreateDto itemDto)        
        {
            return new DocumentRule
            {
                //DocumentOwnerType = itemDto.DocumentOwnerType.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToDocumentRule

        public static DocumentRule ToDocumentRule(this DocumentRuleUpdateDto itemDto)
        {
            return new DocumentRule
            {
                ID = itemDto.ID.Value,
                Description = itemDto.Description,
                DocumentOwnerType = itemDto.DocumentOwnerType.Value,
                AuditCycleDocumentType = itemDto.AuditCycleDocumentType,
                AuditDocumentType = itemDto.AuditDocumentType,
                WarningDays = itemDto.WarningDays.Value,
                CriticalDays = itemDto.CriticalDays.Value,
                IsRequired = itemDto.IsRequired.Value,
                Status = itemDto.Status.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToDocumentRule

        public static DocumentRule ToDocumentRule(this DocumentRuleDeleteDto itemDto)
        {
            return new DocumentRule
            {
                ID = itemDto.ID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToDocumentRule

    } // DocumentRuleMapper
}