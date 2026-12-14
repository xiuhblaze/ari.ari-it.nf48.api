using Arysoft.ARI.NF48.Api.Enumerations;
using System;

namespace Arysoft.ARI.NF48.Api.Models
{
    public class AuditStatusHistory : BaseModel
    {
        public Guid AuditID { get; set; }

        public AuditStatusType OldStatus { get; set; }

        public AuditStatusType NewStatus { get; set; }

        public string ChangedBy { get; set; }

        public string Comments { get; set; }
    } // AuditStatusHistory
}