using Arysoft.ARI.NF48.Api.Enumerations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.Models.DTOs
{
    public class StandardSummaryDto
    {
        public Guid ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public StandardBaseType? StandardBase { get; set; }

        public StatusType Status { get; set; }
    } // StandardSummaryDto

    public class StandardListDto
    {
        public Guid ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public StandardBaseType? StandardBase { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }

        // RELATIONS

        public int AuditorsCount { get; set; }

        public int OrganizationsCount { get; set; }
    } // StandardItemListDto

    [Obsolete("Sustituir por StandardListDto", false)]
    public class StandardItemListDto
    {
        public Guid ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public StandardBaseType? StandardBase { get; set; }

        public StatusType Status { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }

        // RELATIONS

        public int AuditorsCount { get; set; }

        // public int CatAuditorDocumentsCount { get; set; }

        // public int CertificatesCount { get; set; }

        public int OrganizationsCount { get; set; }

    } // StandardItemListDto

    public class StandardDetailDto
    {
        public Guid ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public StandardBaseType? StandardBase { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }

        // RELATIONS

        public IReadOnlyList<AuditorStandardItemListDto> Auditors { get; set; }

        public IReadOnlyList<OrganizationStandardSummaryDto> Organizations { get; set; }
    } // StandardDetailDto

    [Obsolete("Sustituir por StandardDetailDto", false)]
    public class StandardItemDetailDto
    {
        public Guid ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public StandardBaseType? StandardBase { get; set; }

        public StatusType Status { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedUser { get; set; }

        // RELATIONS

        public IEnumerable<AuditorStandardItemListDto> Auditors { get; set; }

        public IEnumerable<OrganizationStandardItemListDto> Organizations { get; set; }
    } // StandardItemDetailDto

    [Obsolete("Sustituir por StandardCreateDto", false)]
    public class StandardPostDto
    {
        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // StandardPostDto

    public class StandardCreateDto
    {
        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // StandardPostDto

    [Obsolete("Sustituir por StandardUpdateDto", false)]
    public class StandardPutDto
    {
        [Required]
        public Guid ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        [Required]
        public StandardBaseType? StandardBase { get; set; }

        [Required]
        public StatusType Status { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // StandardPutDto

    public class StandardUpdateDto
    {
        [Required]
        public Guid ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        [Required]
        public StandardBaseType? StandardBase { get; set; }

        [Required]
        public StatusType Status { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // StandardPutDto

    public class StandardDeleteDto
    {
        [Required]
        public Guid ID { get; set; }

        [Required]
        [StringLength(50)]
        public string UpdatedUser { get; set; }
    } // StandardDeleteDto 
}