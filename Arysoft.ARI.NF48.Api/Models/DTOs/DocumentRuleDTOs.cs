using Arysoft.ARI.NF48.Api.Enumerations;
using System;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.Models.DTOs
{
    public class DocumentRuleSummaryDto
    {
        public Guid ID { get; set; }

        public DocumentRuleOwnerType? DocumentOwnerType { get; set; }

        public string Description { get; set; }

        public AuditCycleDocumentType? AuditCycleDocumentType { get; set; }

        public AuditDocumentType? AuditDocumentType { get; set; }

        public int? WarningDays { get; set; }

        public int? CriticalDays { get; set; }

        public bool? IsRequired { get; set; }

        public StatusType Status { get; set; }
    } // DocumentRuleSummaryDto

    public class DocumentRuleDetailDto
    {
        public Guid ID { get; set; }

        public DocumentRuleOwnerType? DocumentOwnerType { get; set; }

        public string Description { get; set; }

        public AuditCycleDocumentType? AuditCycleDocumentType { get; set; }

        public AuditDocumentType? AuditDocumentType { get; set; }

        public int? WarningDays { get; set; }

        public int? CriticalDays { get; set; }

        public bool? IsRequired { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }
    } // DocumentRuleDetailDto

    public class DocumentRuleCreateDto
    {
        //[Required(ErrorMessage = "The owner type is required")]
        //[EnumDataType(typeof(DocumentRuleOwnerType))]
        //public DocumentRuleOwnerType? DocumentOwnerType { get; set; }

        [Required(ErrorMessage = "The user who updates is required.")]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // DocumentRuleCreateDto

    public class DocumentRuleUpdateDto
    {
        [Required]
        public Guid? ID { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required(ErrorMessage = "The owner type is required")]
        [EnumDataType(typeof(DocumentRuleOwnerType))]
        public DocumentRuleOwnerType? DocumentOwnerType { get; set; }

        [Required]
        [EnumDataType(typeof(AuditCycleDocumentType))]
        public AuditCycleDocumentType? AuditCycleDocumentType { get; set; }

        [Required]
        [EnumDataType(typeof(AuditDocumentType))]
        public AuditDocumentType? AuditDocumentType { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int? WarningDays { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int? CriticalDays { get; set; }

        [Required]
        public bool? IsRequired { get; set; }

        [Required]
        [EnumDataType(typeof(StatusType))]
        public StatusType? Status { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // DocumentRuleUpdateDto

    public class DocumentRuleDeleteDto
    {
        [Required]
        public Guid? ID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // DocumentRuleDeleteDto
}