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
    public class StandardsController : ApiController
    {
        private readonly StandardService _standardService;

        // CONSTRUCTOR 

        public StandardsController()
        {
            _standardService = new StandardService();
        } // StandardsController

        // ENDPOINT

        // GET: api/Standards
        [HttpGet]
        [ResponseType(typeof(ApiResponse<IEnumerable<StandardListDto>>))]
        public async Task<IHttpActionResult> GetStandards([FromUri]StandardQueryFilters filters)
        {
            var items = await _standardService.Gets(filters);
            var itemsDto = items
                .Select(i => i.ToListDto())
                .ToList();
            var response = new ApiResponse<IEnumerable<StandardListDto>>(itemsDto)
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
        } // GetStandards

        // GET: api/Standards/5
        [HttpGet]
        [ResponseType(typeof(ApiResponse<StandardDetailDto>))]
        public async Task<IHttpActionResult> GetStandard(Guid id)
        {
            var item = await _standardService.GetAsync(id)
                ?? throw new BusinessException("Item not found");
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<StandardDetailDto>(itemDto);

            return Ok(response);
        } // GetStandard

        // POST: api/Standards
        [HttpPost]
        [ResponseType(typeof(ApiResponse<StandardDetailDto>))]
        public async Task<IHttpActionResult> PostStandard([FromBody] StandardCreateDto itemCreateDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            var itemCreate = itemCreateDto.ToStandard();
            var item = await _standardService.AddAsync(itemCreate);
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<StandardDetailDto>(itemDto);

            return Ok(response);
        } // PostStandard

        // PUT: api/Standards/5
        [HttpPut]
        [ResponseType(typeof(ApiResponse<StandardDetailDto>))]
        public async Task<IHttpActionResult> PutStandard(Guid id, [FromBody] StandardUpdateDto itemUpdateDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemUpdateDto.ID)
                throw new BusinessException("ID mismatch");

            var itemUpdated = itemUpdateDto.ToStandard();
            var item = await _standardService.UpdateAsync(itemUpdated);
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<StandardDetailDto>(itemDto);

            return Ok(response);
        } // PutStandard

        // DELETE: api/Standards/5
        [HttpDelete]
        [ResponseType(typeof(ApiResponse<bool>))]
        public async Task<IHttpActionResult> DeleteAsync(Guid id, [FromBody] StandardDeleteDto itemDeleteDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDeleteDto.ID)
                throw new BusinessException("ID mismatch");

            var item = itemDeleteDto.ToStandard();
            await _standardService.DeleteAsync(item);
            var response = new ApiResponse<bool>(true);

            return Ok(response);
        } // DeleteAsync         
    }
}