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
    public class AuditStatusHistoriesController : ApiController
    {
        private readonly AuditStatusHistoryService _service;

        // CONSTRUCTOR

        public AuditStatusHistoriesController()
        {
            _service = new AuditStatusHistoryService();
        } // AuditStatusHistoryController

        // ENDPOINTS

        // GET: api/AuditStatusHistories
        [HttpGet]
        [ResponseType(typeof(ApiResponse<IEnumerable<AuditStatusHistorySummaryDto>>))]
        public async Task<IHttpActionResult> GetAuditStatusHistories([FromUri] AuditStatusHistoryQueryFilters filters)
        {
            if (!ModelState.IsValid)
                throw new BusinesException(Strings.GetModelStateErrors(ModelState));

            var items = await _service.Gets(filters);
            var itemsDto = items
                .Select(x => x.ToSummaryDto())
                .ToList();
            var response = new ApiResponse<IEnumerable<AuditStatusHistorySummaryDto>>(itemsDto)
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
        } // GetAuditStatusHistories

        // GET: api/AuditStatusHistories/5
        [HttpGet]
        [ResponseType(typeof(ApiResponse<AuditStatusHistoryDetailDto>))]
        public async Task<IHttpActionResult> GetAuditStatusHistory(Guid id)
        {
            var item = await _service.GetAsync(id)
                ?? throw new BusinesException("Item not found");
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<AuditStatusHistoryDetailDto>(itemDto);
            return Ok(response);
        } // GetAuditStatusHistory

        //// POST: api/AuditStatusHistories
        //[HttpPost]
        //[ResponseType(typeof(ApiResponse<AuditStatusHistoryDetailDto>))]
        //public async Task<IHttpActionResult> PostAuditStatusHistory([FromBody] AuditStatusHistoryCreateDto itemCreateDto)
        //{
        //    if (!ModelState.IsValid)
        //        throw new BusinessException(Strings.GetModelStateErrors(ModelState));

        //    var itemCreate = itemCreateDto.ToAuditStatusHistory();
        //    var item = await _service.CreateAsync(itemCreate);
        //    var itemDto = item.ToDetailDto();
        //    var response = new ApiResponse<AuditStatusHistoryDetailDto>(itemDto);

        //    return Ok(response);
        //} // PostAuditStatusHistory

        // PUT: api/AuditStatusHistories/5
        [HttpPut]
        [ResponseType(typeof(ApiResponse<AuditStatusHistoryDetailDto>))]
        public async Task<IHttpActionResult> PutAuditStatusHistory(Guid id, [FromBody] AuditStatusHistoryUpdateDto itemUpdateDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemUpdateDto.ID.Value)
                throw new BusinessException("ID mismatch");

            var itemUpdated = itemUpdateDto.ToAuditStatusHistory();
            var item = await _service.UpdateAsync(itemUpdated);
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<AuditStatusHistoryDetailDto>(itemDto);

            return Ok(response);
        } // PutAuditStatusHistory

        //public async Task<IHttpActionResult> DeleteAsync(Guid id, [FromBody] AuditStatusHistoryDeleteDto itemDeleteDto)
        //{
        //    if (!ModelState.IsValid)
        //        throw new BusinessException(Strings.GetModelStateErrors(ModelState));

        //    if (id != itemDeleteDto.ID)
        //        throw new BusinessException("ID mismatch");

        //    var item = itemDeleteDto.ToAuditStatusHistory();
        //    await _service.DeleteAsync(item);
        //    var response = new ApiResponse<bool>(true);

        //    return Ok(response);
        //} // DeleteAsync

    } // AuditStatusHistoriesController
}