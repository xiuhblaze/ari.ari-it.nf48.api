using Arysoft.ARI.NF48.Api.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.QueryFilters
{
    public class DocumentRuleQueryFilters : BaseQueryFilters
    {
        [EnumDataType(typeof(StatusType))]
        public StatusType? Status { get; set; }

        [EnumDataType(typeof(DocumentRuleOrderType))]
        public DocumentRuleOrderType? Order { get; set; }
    } // DocumentRuleQueryFilters
}