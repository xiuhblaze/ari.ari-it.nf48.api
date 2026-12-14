using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using Arysoft.ARI.NF48.Api.Tools;
using System.Collections.Generic;
using System.Linq;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public class ShiftMapping
    {
        public static IEnumerable<ShiftListDto> ShiftsToListDto(IEnumerable<Shift> items)
        {
            var itemsDto = new List<ShiftListDto>();

            foreach(var item in items)
            {
                itemsDto.Add(ShiftToItemListDto(item));
            }

            return itemsDto;
        } // ShiftsToListDto

        public static ShiftListDto ShiftToItemListDto(Shift item)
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
        } // ShiftToItemListDto

        public static ShiftDetailDto ShiftToItemDetailDto(Shift item)
        {
            var itemDto = new ShiftDetailDto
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
                Notes = item.Notes != null
                    ? NoteMapping.NotesToListDto(
                        item.Notes.OrderByDescending(n => n.Created)
                        ).ToList()
                    : null
            };

            return itemDto;
        } // ShiftToItemDetailDto

        public static Shift ItemCreateDtoToShift(ShiftCreateDto itemDto)
        {
            return new Shift
            {
                SiteID = itemDto.SiteID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ItemCreateDtoToShift

        public static Shift ItemEditDtoToShift(ShiftUpdateDto itemDto)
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
        } // ItemEditDtoToShift

        public static Shift ItemDeleteDtoToShift(ShiftDeleteDto itemDto)
        {
            return new Shift
            {
                ID = itemDto.ID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ItemEditDtoToShift
    }
}