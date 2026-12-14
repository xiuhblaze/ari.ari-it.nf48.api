using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class AuditDocumentMapper
    {
        public static AuditDocumentSummaryDto ToSummaryDto(this AuditDocument item)
        {
            return new AuditDocumentSummaryDto
            { 
                ID = item.ID,
                Filename = item.Filename,
                Comments = item.Comments,
                DocumentType = item.DocumentType,
                UploadedBy = item.UploadedBy,
                Status = item.Status
            };
        } // ToSummaryDto

        public static AuditDocumentListDto ToListDto(this AuditDocument item)
        {
            return new AuditDocumentListDto
            { 
                ID = item.ID,
                AuditID = item.AuditID,
                Filename = item.Filename,
                Comments = item.Comments,
                DocumentType = item.DocumentType,
                UploadedBy = item.UploadedBy,
                Status = item.Status
            };
        } // ToListDto

        public static AuditDocumentDetailDto ToDetailDto(this AuditDocument item)
        {
            return new AuditDocumentDetailDto
            {
                ID = item.ID,
                AuditID = item.AuditID,
                Filename = item.Filename,
                Comments = item.Comments,
                DocumentType = item.DocumentType,
                OtherDescription = item.OtherDescription,
                UploadedBy = item.UploadedBy,
                IsWitnessIncluded = item.IsWitnessIncluded,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser,
                Audit = item.Audit.ToSummaryDto(),
                AuditStandards = item.AuditStandards.Select(i => i.ToSummaryDto())
            };
        } // ToDetailDto

    } // AuditDocumentMapper
}