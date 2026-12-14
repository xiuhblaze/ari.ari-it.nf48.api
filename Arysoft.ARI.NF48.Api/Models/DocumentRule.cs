using Arysoft.ARI.NF48.Api.Enumerations;

namespace Arysoft.ARI.NF48.Api.Models
{
    public class DocumentRule : BaseModel
    {
        public string Description { get; set; }

        public DocumentRuleOwnerType? DocumentOwnerType { get; set; }

        public AuditCycleDocumentType? AuditCycleDocumentType { get; set; }

        public AuditDocumentType? AuditDocumentType { get; set; }

        public int? WarningDays { get; set; }

        public int? CriticalDays { get; set; }

        public bool? IsRequired { get; set; }
    } // DocumentRule
}