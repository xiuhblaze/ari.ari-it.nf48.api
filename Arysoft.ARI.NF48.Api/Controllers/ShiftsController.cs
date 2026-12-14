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
    public class ShiftsController : ApiController
    {
        private ShiftService _shiftService;

        // CONSTRUCTOR

        public ShiftsController()
        { 
            _shiftService = new ShiftService();
        }

        // GET: api/Shift
        [HttpGet]
        [ResponseType(typeof(ApiResponse<IEnumerable<ShiftListDto>>))]
        public IHttpActionResult GetShifts([FromUri] ShiftQueryFilters filters)
        {
            var items = _shiftService.Gets(filters);
            var itemsDto = items
                .Select(s => s.ToListDto()).ToList();
            var response = new ApiResponse<IEnumerable<ShiftListDto>>(itemsDto)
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
        } // GetShifts

        // GET: api/Shift/5
        [ResponseType(typeof(ApiResponse<ShiftDetailDto>))]
        public async Task<IHttpActionResult> GetShift(Guid id)
        {
            var item = await _shiftService.GetAsync(id)
                ?? throw new BusinessException("Item not found");

            //var itemDto = ShiftMapping.ShiftToItemDetailDto(item);
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<ShiftDetailDto>(itemDto);

            return Ok(response);
        } // GetShift

        // POST: api/Shift
        [ResponseType(typeof(ApiResponse<ShiftDetailDto>))]
        public async Task<IHttpActionResult> PostShift([FromBody] ShiftCreateDto itemDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            var itemToAdd = itemDto.ToShift();
            var item = await _shiftService.CreateAsync(itemToAdd);
            var createdItemDto = item.ToDetailDto(); 
            var response = new ApiResponse<ShiftDetailDto>(createdItemDto);

            return Ok(response);
        } // PostShift

        // PUT: api/Shift/5
        [HttpPut]
        [ResponseType(typeof(ApiResponse<ShiftDetailDto>))]
        public async Task<IHttpActionResult> PutShift(Guid id, [FromBody] ShiftUpdateDto itemDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDto.ID)
                throw new BusinessException("ID mismatch");

            var item = itemDto.ToShift();
            item = await _shiftService.UpdateAsync(item);
            var updatedItemDto = item.ToDetailDto();
            var response = new ApiResponse<ShiftDetailDto>(updatedItemDto);

            return Ok(response);
        } // PutShift

        // DELETE: api/Shift/5
        [ResponseType(typeof(ApiResponse<bool>))]
        public async Task<IHttpActionResult> DeleteShift(Guid id, [FromBody] ShiftDeleteDto itemDto)
        {
            if (!ModelState.IsValid) 
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDto.ID) 
                throw new BusinessException("ID mismatch");

            var item = itemDto.ToShift();
            await _shiftService.DeleteAsync(item);
            var response = new ApiResponse<bool>(true);

            return Ok(response);
        } // DeleteShift

    }
}
