using Arysoft.ARI.NF48.Api.CustomEntities;
using Arysoft.ARI.NF48.Api.Exceptions;
using Arysoft.ARI.NF48.Api.Mappings;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using Arysoft.ARI.NF48.Api.QueryFilters;
using Arysoft.ARI.NF48.Api.Response;
using Arysoft.ARI.NF48.Api.Services;
using Arysoft.ARI.NF48.Api.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace Arysoft.ARI.NF48.Api.Controllers
{
    public class SitesController : ApiController
    {   
        private readonly SiteService _siteService;

        // CONSTRUCTOR

        public SitesController()
        {
            _siteService = new SiteService();
        }

        [HttpGet]
        [ResponseType(typeof(ApiResponse<IEnumerable<SiteListDto>>))]
        public IHttpActionResult GetSites([FromUri] SiteQueryFilters filters)
        {
            var items = _siteService.Gets(filters);
            //var itemsDto = SiteMapping.SiteToListDto(items);
            var itemsDto = items
                .Select(s => s.ToListDto()).ToList();
            var response = new ApiResponse<IEnumerable<SiteListDto>>(itemsDto)
            {
                Meta = new Metadata
                {
                    TotalCount = items.TotalCount,
                    PageSize = items.PageSize,
                    CurrentPage = items.CurrentPage,
                    TotalPages = items.TotalPages,
                    HasPreviousPage = items.HasPreviousPage,
                    HasNextPage = items.HasNextPage
                }
            };
            
            return Ok(response);
        } // GetSites

        [HttpGet]
        [Route("api/sites/proposal/{id}")]
        [ResponseType(typeof(ApiResponse<IEnumerable<SiteListDto>>))]
        public async Task<IHttpActionResult> GetSitesByProposalID(Guid id)
        {
            var items = await _siteService.GetsByProposalID(id);
            var itemsDto = items
                .Select(s => s.ToListDto()).ToList(); // SiteMapping.SiteToListDto(items);
            var response = new ApiResponse<IEnumerable<SiteListDto>>(itemsDto);

            return Ok(response);
        } // GetSitesByProposalID

        [ResponseType(typeof(ApiResponse<SiteDetailDto>))]
        public async Task<IHttpActionResult> GetSite(Guid id)
        {
            var item = await _siteService.GetAsync(id)
                ?? throw new BusinessException("Item not found");
            //var itemDto = await SiteMapping.SiteToItemDetailDto(item);
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<SiteDetailDto>(itemDto);

            return Ok(response);
        } // GetSite

        // POST: api/Site
        [ResponseType(typeof(ApiResponse<SiteDetailDto>))]
        public async Task<IHttpActionResult> PostSite([FromBody] SiteCreateDto itemDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            //var itemToAdd = SiteMapping.ItemCreateDtoToSite(siteDto);
            var item = itemDto.ToSite();
            item = await _siteService.CreateAsync(item);
            var createdItemDto = item.ToDetailDto(); //await SiteMapping.SiteToItemDetailDto(item);
            var response = new ApiResponse<SiteDetailDto>(createdItemDto);

            return Ok(response);
        } // PostSite

        // PUT: api/Site/5
        [ResponseType(typeof(ApiResponse<SiteDetailDto>))]
        public async Task<IHttpActionResult> PutSite(Guid id, [FromBody] SiteUpdateDto itemDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDto.ID)
                throw new BusinessException("ID mismatch");

            //var itemToEdit = SiteMapping.ItemEditDtoToSite(itemEditDto);
            var item = itemDto.ToSite();
            item = await _siteService.UpdateAsync(item);
            var updatedItemDto = item.ToDetailDto(); //await SiteMapping.SiteToItemDetailDto(item);
            var response = new ApiResponse<SiteDetailDto>(updatedItemDto);
                        
            return Ok(response);
        } // PutSite

        // DELETE: api/Site/5
        [ResponseType(typeof(ApiResponse<bool>))]
        public async Task<IHttpActionResult> DeleteSite(Guid id, [FromBody] SiteDeleteDto itemDto)
        {
            if (!ModelState.IsValid) 
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDto.ID) 
                throw new BusinessException("ID mismatch");

            var item = itemDto.ToSite(); // SiteMapping.ItemDeleteDtoToSite(itemDeleteDto);
            await _siteService.DeleteAsync(item);
            var response = new ApiResponse<bool>(true);

            return Ok(response);
        } // DeleteSite
    }
}
