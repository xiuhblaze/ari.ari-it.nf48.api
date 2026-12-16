using Arysoft.ARI.NF48.Api.Enumerations;
using System;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.Models.DTOs
{
    public class AuditStatusHistorySummaryDto
    {
        public Guid ID { get; set; }

        public AuditStatusType OldStatus { get; set; }

        public AuditStatusType NewStatus { get; set; }

        public string ChangedBy { get; set; }

        public string Comments { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }
    } // AuditStatusHistorySummaryDto

    public class AuditStatusHistoryDetailDto
    {
        public Guid ID { get; set; }

        public Guid AuditID { get; set; }

        public AuditStatusType OldStatus { get; set; }

        public AuditStatusType NewStatus { get; set; }

        public string ChangedBy { get; set; }

        public string Comments { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }
    } // AuditStatusHistoryDetailDto

    public class AuditStatusHistoryCreateDto
    {
        [Required]
        public Guid? AuditID { get; set; }

        [Required]
        [EnumDataType(typeof(AuditStatusType))]
        public AuditStatusType? OldStatus { get; set; }

        [Required]
        [EnumDataType(typeof(AuditStatusType))]
        public AuditStatusType? NewStatus { get; set; }

        [Required]
        [StringLength(50)]
        public string ChangedBy { get; set; }

        [Required]
        [StringLength(250)]
        public string Comments { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // AuditStatusHistoryCreateDto

    public class AuditStatusHistoryUpdateDto
    {
        [Required]
        public Guid? ID { get; set; }

        [Required]
        [StringLength(250)]
        public string Comments { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // AuditStatusHistoryUpdateDto

    public class AuditStatusHistoryDeleteDto
    {
        [Required]
        public Guid? ID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // AuditStatusHistoryDeleteDto
}