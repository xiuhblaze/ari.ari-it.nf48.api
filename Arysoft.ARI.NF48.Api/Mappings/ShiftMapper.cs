using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using Arysoft.ARI.NF48.Api.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class ShiftMapper
    {
        public static ShiftSummaryDto ToSummaryDto(this Shift item)
        {
            return new ShiftSummaryDto
            {
                ID = item.ID,
                Type = item.Type,
                WorkersOnSite = item.WorkersOnSite ?? 0,
                WorkersOffSite = item.WorkersOffSite ?? 0,
                TotalWorkers = OrganizationCalculations.GetTotalWorkers(item),
                ActivitiesDescription = item.ActivitiesDescription,
                Status = item.Status
            };
        } // ToSummaryDto

        public static ShiftListDto ToListDto(this Shift item)
        {
            return new ShiftListDto
            {
                ID = item.ID,
                Type = item.Type,
                WorkersOnSite = item.WorkersOnSite ?? 0,
                WorkersOffSite = item.WorkersOffSite ?? 0,
                TotalWorkers = OrganizationCalculations.GetTotalWorkers(item),
                ActivitiesDescription = item.ActivitiesDescription,
                ShiftStart = item.ShiftStart,
                ShiftEnd = item.ShiftEnd,
                ShiftStart2 = item.ShiftStart2,
                ShiftEnd2 = item.ShiftEnd2,
                ExtraInfo = item.ExtraInfo,
                Status = item.Status,
                NotesCount = item.Notes != null
                    ? item.Notes.Count
                    : 0
            };
        } // ToListDto

        public static ShiftDetailDto ToDetailDto(this Shift item)
        {
            return new ShiftDetailDto
            {
                ID = item.ID,
                SiteID = item.SiteID,
                Type = item.Type,
                WorkersOnSite = item.WorkersOnSite ?? 0,
                WorkersOffSite = item.WorkersOffSite ?? 0,
                TotalWorkers = OrganizationCalculations.GetTotalWorkers(item),
                ActivitiesDescription = item.ActivitiesDescription,
                ShiftStart = item.ShiftStart,
                ShiftEnd = item.ShiftEnd,
                ShiftStart2 = item.ShiftStart2,
                ShiftEnd2 = item.ShiftEnd2,
                ExtraInfo = item.ExtraInfo,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser,
                // RELATIONS
                Site = item.Site != null
                    ? SiteMapping.SiteToItemListDto(item.Site)
                    : null,
                Notes = item.Notes?
                    .Select(n => n.ToDetailDto()).ToList(),
            };
        } // ToDetailDto

        public static Shift ToShift(this ShiftCreateDto itemDto)
        {
            return new Shift
            { 
                SiteID = itemDto.SiteID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToShift: Create

        public static Shift ToShift(this ShiftUpdateDto itemDto)
        {
            return new Shift
            { 
                ID = itemDto.ID.Value,
                Type = itemDto.Type,
                WorkersOnSite = itemDto.WorkersOnSite,
                WorkersOffSite = itemDto.WorkersOffSite,
                ActivitiesDescription = itemDto.ActivitiesDescription,
                ShiftStart = itemDto.ShiftStart,
                ShiftEnd = itemDto.ShiftEnd,
                ShiftStart2 = itemDto.ShiftStart2,
                ShiftEnd2 = itemDto.ShiftEnd2,
                ExtraInfo = itemDto.ExtraInfo,
                Status = itemDto.Status.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToShift: Update

        public static Shift ToShift(this ShiftDeleteDto itemDto)
        {
            return new Shift
            {
                ID = itemDto.ID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToShift: Delete

    } // ShiftMapper
}