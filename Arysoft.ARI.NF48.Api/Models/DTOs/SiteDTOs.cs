using Arysoft.ARI.NF48.Api.Enumerations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.Models.DTOs
{
    public class SiteSummaryDto
    {
        public Guid ID { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public SiteType Type { get; set; }

        public StatusType Status { get; set; }
    } // SiteSummaryDto

    public class SiteListDto
    {
        public Guid ID { get; set; }

        public Guid OrganizationID { get; set; }

        public string OrganizationName { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string Country { get; set; }

        public SiteType Type { get; set; }

        public string LocationURL { get; set; }

        public StatusType Status { get; set; }

        public int TotalWorkersOnSite { get; set; }

        public int TotalWorkersOffSite { get; set; }

        public int TotalWorkers { get; set; }

        public IReadOnlyCollection<ShiftSummaryDto> Shifts { get; set; }
    } // SiteListDto

    [Obsolete("Sustituir por SiteListDto", false)]
    public class SiteItemListDto
    {
        public Guid ID { get; set; }

        public Guid OrganizationID { get; set; }

        public string OrganizationName { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string Country { get; set; }

        public SiteType Type { get; set; }

        public string LocationURL { get; set; }

        public StatusType Status { get; set; }

        public int TotalWorkersOnSite { get; set; }

        public int TotalWorkersOffSite { get; set; }

        public int TotalWorkers { get; set; }

        public IEnumerable<ShiftListDto> Shifts { get; set; }

    } // SiteItemListDto

    public class SiteDetailDto
    {
        public Guid ID { get; set; }

        public Guid OrganizationID { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string Country { get; set; }

        public SiteType Type { get; set; }

        public string LocationURL { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }

        public OrganizationSummaryDto Organization { get; set; }

        public IReadOnlyList<ShiftSummaryDto> Shifts { get; set; }
    } // SiteDetailDto

    [Obsolete("Sustituir por SiteDetailDto", false)]
    public class SiteItemDetailDto
    {
        public Guid ID { get; set; }

        public Guid OrganizationID { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string Country { get; set; }

        public SiteType Type { get; set; }

        public string LocationURL { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }

        public IEnumerable<ShiftListDto> Shifts { get; set; } 

        public OrganizationItemListDto Organization { get; set; } 

    } // SiteItemDetailDto

    public class SiteCreateDto
    {
        [Required]
        public Guid? OrganizationID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // SiteCreateDto

    public class SiteUpdateDto
    {
        [Required]
        public Guid? ID { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(50)]
        public string Country { get; set; }

        [Required]
        [EnumDataType(typeof(SiteType))]
        public SiteType? Type { get; set; }

        [StringLength(250)]
        public string LocationURL { get; set; }

        [Required]
        [EnumDataType(typeof(StatusType))]
        public StatusType? Status { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // SitePutDto

    public class SiteDeleteDto
    {
        [Required]
        public Guid? ID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // SiteDeleteDto
}