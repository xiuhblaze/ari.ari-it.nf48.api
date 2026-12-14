using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class AuditStatusHistoryMapper
    {
        public static AuditStatusHistorySummaryDto ToSummaryDto(this AuditStatusHistory item)
        {
            return new AuditStatusHistorySummaryDto
            { 
                OldStatus = item.OldStatus,
                NewStatus = item.NewStatus,
                ChangedBy = item.ChangedBy,
                Comments = item.Comments,
                Status = item.Status,
            };
        } // ToSummaryDto

        public static AuditStatusHistoryDetailDto ToDetailDto(this AuditStatusHistory item)
        {
            return new AuditStatusHistoryDetailDto
            { 
                ID = item.ID,
                AuditID = item.AuditID,
                OldStatus = item.OldStatus,
                NewStatus = item.NewStatus,
                ChangedBy = item.ChangedBy,
                Comments = item.Comments,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser
            };
        } // ToDetailDto

        public static AuditStatusHistory ToAuditStatusHistory(this AuditStatusHistoryCreateDto itemDto)
        {
            return new AuditStatusHistory
            { 
                AuditID = itemDto.AuditID.Value,
                OldStatus = itemDto.OldStatus.Value,
                NewStatus = itemDto.NewStatus.Value,
                ChangedBy = itemDto.ChangedBy,
                Comments = itemDto.Comments,
                UpdatedUser= itemDto.UpdatedUser
            };
        } // ToAuditStatusHistory

        public static AuditStatusHistory ToAuditStatusHistory(this AuditStatusHistoryUpdateDto itemDto)
        {
            return new AuditStatusHistory
            { 
                ID = itemDto.ID.Value,
                Comments = itemDto.Comments,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToAuditStatusHistory

        public static AuditStatusHistory ToAuditStatusHistory(this AuditStatusHistoryDeleteDto itemDto)
        {
            return new AuditStatusHistory
            {
                ID = itemDto.ID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToAuditStatusHistory

    } // AuditStatusHistoryMapper
}