using Arysoft.ARI.NF48.Api.Enumerations;
using System;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.Models.DTOs
{
    public class CalendarBlockListDto
    {
        public Guid ID { get; set; }

        public Guid? OwnerID { get; set; }

        public CalendarBlockType? BlockType { get; set; }

        public string Description { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public CalendarBlockOwnerType? OwnerType { get; set; }

        public bool AllowOverride { get; set; }

        public StatusType Status { get; set; }

        // Relations

        public string OwnerName { get; set; }
    } // CalendarBlockListDto

    public class CalendarBlockDetailDto
    {
        public Guid ID { get; set; }

        public Guid? OwnerID { get; set; }

        public CalendarBlockType? BlockType { get; set; }

        public string Description { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public CalendarBlockOwnerType? OwnerType { get; set; }

        public bool AllowOverride { get; set; }

        public string ExtraInfo { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }
    } // CalendarBlockDetailDto

    public class CalendarBlockCreateDto
    {
        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // CalendarBlockCreateDto

    public class CalendarBlockUpdateDto
    {
        [Required]
        public Guid? ID { get; set; }

        public Guid? OwnerID { get; set; }

        [EnumDataType(typeof(CalendarBlockType))]
        public CalendarBlockType? BlockType { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }

        [Required]
        public DateTime? EndDate { get; set; }

        [Required]
        [EnumDataType(typeof(CalendarBlockOwnerType))]
        public CalendarBlockOwnerType? OwnerType { get; set; }

        [Required]
        public bool? AllowOverride { get; set; }

        [StringLength(500)]
        public string ExtraInfo { get; set; }

        [Required]
        [EnumDataType(typeof(StatusType))]
        public StatusType? Status { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // CalendarBlockUpdateDto

    public class CalendarBlockDeleteDto
    {
        [Required]
        public Guid? ID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // CalendarBlockDeleteDto
}