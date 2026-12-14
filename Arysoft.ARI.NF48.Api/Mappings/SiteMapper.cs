using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using Arysoft.ARI.NF48.Api.Tools;
using System.Linq;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class SiteMapper
    {
        public static SiteSummaryDto ToSummaryDto(this Site item)
        {
            return new SiteSummaryDto
            { 
                ID = item.ID,
                Description = item.Description,
                Address = item.Address,
                Type = item.Type,
                Status = item.Status,
            };
        } // ToSummaryDto

        public static SiteListDto ToListDto(this Site item) 
        {
            return new SiteListDto
            { 
                ID = item.ID,
                OrganizationID = item.OrganizationID,
                OrganizationName = item.Organization?.Name,
                Description = item.Description,
                Address = item.Address,
                Country = item.Country,
                Type = item.Type,
                LocationURL = item.LocationURL,
                Status = item.Status,
                TotalWorkersOnSite = OrganizationCalculations.GetWorkersOnSite(item),
                TotalWorkersOffSite = OrganizationCalculations.GetWorkersOffSite(item),
                TotalWorkers = OrganizationCalculations.GetTotalWorkers(item),
                Shifts = item.Shifts?.Select(s => s.ToSummaryDto()).ToList(), // Para el preview del AppForm
            };
        } // ToListDto

        public static SiteDetailDto ToDetailDto(this Site item)
        {
            return new SiteDetailDto
            {
                ID = item.ID,
                OrganizationID = item.OrganizationID,
                Description = item.Description,
                Address = item.Address,
                Country = item.Country,
                Type = item.Type,
                LocationURL = item.LocationURL,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser,
                Organization = item.Organization?.ToSummaryDto(),
                Shifts = item.Shifts?.Select(s => s.ToSummaryDto()).ToList()
            };
        } // ToDetailDto

        public static Site ToSite(this SiteCreateDto itemDto)
        {
            return new Site
            { 
                OrganizationID = itemDto.OrganizationID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToSite: Create

        public static Site ToSite(this SiteUpdateDto itemDto)
        {
            return new Site
            {
                ID = itemDto.ID.Value,
                Description = itemDto.Description,
                Address = itemDto.Address,
                Country = itemDto.Country,
                Type = itemDto.Type.Value,
                LocationURL = itemDto.LocationURL,
                Status = itemDto.Status.Value,
                UpdatedUser= itemDto.UpdatedUser,
            };
        } // ToSite: Update

        public static Site ToSite(this SiteDeleteDto itemDto)
        {
            return new Site
            { 
                ID = itemDto.ID.Value,
                UpdatedUser = itemDto.UpdatedUser
            };
        }  // ToSite: Delete

    } // SiteMapper
}