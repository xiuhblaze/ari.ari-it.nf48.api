using Arysoft.ARI.NF48.Api.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.QueryFilters
{
    public class AuditStatusHistoryQueryFilters : BaseQueryFilters
    {
        [EnumDataType(typeof(StatusType), ErrorMessage = "The value for {0} is not valid")]
        public StatusType? Status { get; set; }

        [Display(Name = "Status history order")]
        [EnumDataType(typeof(AuditStatusHistoryOrderType), ErrorMessage = "The value for {0} is not valid")]
        public AuditStatusHistoryOrderType? Order { get; set; }
    }
}