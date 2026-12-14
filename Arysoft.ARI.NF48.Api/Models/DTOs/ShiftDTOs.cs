using Arysoft.ARI.NF48.Api.Enumerations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.Models.DTOs
{
    public class ShiftSummaryDto
    {
        public Guid ID { get; set; }

        public ShiftType? Type { get; set; }

        public int? WorkersOnSite { get; set; }

        public int? WorkersOffSite { get; set; }

        public int? TotalWorkers { get; set; }

        public string ActivitiesDescription { get; set; }

        public StatusType Status { get; set; }
    } // ShiftSummaryDto

    public class ShiftListDto
    {
        public Guid ID { get; set; }

        public ShiftType? Type { get; set; }

        public int? WorkersOnSite { get; set; }

        public int? WorkersOffSite { get; set; }

        public int? TotalWorkers { get; set; }

        public string ActivitiesDescription { get; set; }

        public TimeSpan? ShiftStart { get; set; }

        public TimeSpan? ShiftEnd { get; set; }

        public TimeSpan? ShiftStart2 { get; set; }

        public TimeSpan? ShiftEnd2 { get; set; }

        public string ExtraInfo { get; set; }

        public StatusType Status { get; set; }

        public int NotesCount { get; set; }
    } // ShiftItemListDto

    public class ShiftDetailDto
    {
        public Guid ID { get; set; }

        public Guid SiteID { get; set; }

        public ShiftType? Type { get; set; }

        public int? WorkersOnSite { get; set; }

        public int? WorkersOffSite { get; set; }

        public int? TotalWorkers { get; set; }

        public string ActivitiesDescription { get; set; }

        public TimeSpan? ShiftStart { get; set; }

        public TimeSpan? ShiftEnd { get; set; }

        public TimeSpan? ShiftStart2 { get; set; }

        public TimeSpan? ShiftEnd2 { get; set; }

        public string ExtraInfo { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }

        // RELATIONS

        public SiteItemListDto Site { get; set; }

        public IReadOnlyList<NoteItemDto> Notes { get; set; }
    } // ShiftItemDetailDto

    public class ShiftCreateDto
    {
        [Required(ErrorMessage = "Site ID is required")]
        public Guid? SiteID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    }

    public class ShiftUpdateDto
    {
        [Required(ErrorMessage = "ID is required")]
        public Guid? ID { get; set; }

        [Required]
        [EnumDataType(typeof(ShiftType))]
        public ShiftType? Type { get; set; }

        [Required(ErrorMessage = "The number of employees is required")]
        public int? WorkersOnSite { get; set; }

        public int? WorkersOffSite { get; set; }

        [StringLength(500)]
        public string ActivitiesDescription { get; set; }

        [Required]
        public TimeSpan? ShiftStart { get; set; }

        [Required]
        public TimeSpan? ShiftEnd { get; set; }

        public TimeSpan? ShiftStart2 { get; set; }

        public TimeSpan? ShiftEnd2 { get; set; }

        [StringLength(1000)]
        public string ExtraInfo { get; set; }

        [Required]
        [EnumDataType(typeof(StatusType))]
        public StatusType? Status { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    }

    public class ShiftDeleteDto
    {
        [Required(ErrorMessage = "ID is required")]
        public Guid? ID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    }
}