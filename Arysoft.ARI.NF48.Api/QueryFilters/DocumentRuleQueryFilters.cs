using Arysoft.ARI.NF48.Api.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Arysoft.ARI.NF48.Api.QueryFilters
{
    public class DocumentRuleQueryFilters : BaseQueryFilters
    {
        public string Text { get; set; }

        [EnumDataType(typeof(StatusType), ErrorMessage = "The value for {0} is not valid")]
        public StatusType? Status { get; set; }

        [Display(Name = "Document rule order")]
        [EnumDataType(typeof(DocumentRuleOrderType), ErrorMessage = "The value for {0} is not valid")]
        public DocumentRuleOrderType? Order { get; set; }
    } // DocumentRuleQueryFilters
}