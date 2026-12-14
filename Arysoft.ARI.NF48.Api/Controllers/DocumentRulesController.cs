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
    public class DocumentRulesController : ApiController
    {
        private readonly DocumentRuleService _service;

        // CONSTRUCTOR

        public DocumentRulesController()
        {
            _service = new DocumentRuleService();
        } // DocumentRulesController

        // ENDPOINTS

        // GET: api/DocumentRules
        [HttpGet]
        [ResponseType(typeof(ApiResponse<IEnumerable<DocumentRuleSummaryDto>>))]
        public async Task<IHttpActionResult> GetDocumentRules([FromUri] DocumentRuleQueryFilters filters)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            var items = await _service.Gets(filters);
            var itemsDto = items
                .Select(i => i.ToSummaryDto())
                .ToList();
            var response = new ApiResponse<IEnumerable<DocumentRuleSummaryDto>>(itemsDto)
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
        } // GetDocumentRules

        // GET: api/DocumentRules/5
        [HttpGet]
        [ResponseType(typeof(ApiResponse<DocumentRuleDetailDto>))]
        public async Task<IHttpActionResult> GetDocumentRule(Guid id)
        {
            var item = await _service.GetAsync(id)
                ?? throw new BusinessException("Item not found");
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<DocumentRuleDetailDto>(itemDto);
            return Ok(response);
        } // GetDocumentRule

        // POST: api/DocumentRules
        [HttpPost]
        [ResponseType(typeof(ApiResponse<DocumentRuleDetailDto>))]
        public async Task<IHttpActionResult> PostStandard([FromBody] DocumentRuleCreateDto itemCreateDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            var itemCreate = itemCreateDto.ToDocumentRule();
            var item = await _service.CreateAsync(itemCreate);
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<DocumentRuleDetailDto>(itemDto);

            return Ok(response);
        } // PostStandard

        // PUT: api/DocumentRules/5
        [HttpPut]
        [ResponseType(typeof(ApiResponse<DocumentRuleDetailDto>))]
        public async Task<IHttpActionResult> PutStandard(Guid id, [FromBody] DocumentRuleUpdateDto itemUpdateDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemUpdateDto.ID.Value)
                throw new BusinessException("ID mismatch");

            var itemUpdated = itemUpdateDto.ToDocumentRule();
            var item = await _service.UpdateAsync(itemUpdated);
            var itemDto = item.ToDetailDto();
            var response = new ApiResponse<DocumentRuleDetailDto>(itemDto);

            return Ok(response);
        } // PutStandard

        // DELETE: api/DocumentRules/5
        [HttpDelete]
        [ResponseType(typeof(ApiResponse<bool>))]
        public async Task<IHttpActionResult> DeleteAsync(Guid id, [FromBody] DocumentRuleDeleteDto itemDeleteDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDeleteDto.ID)
                throw new BusinessException("ID mismatch");

            var item = itemDeleteDto.ToDocumentRule();
            await _service.DeleteAsync(item);
            var response = new ApiResponse<bool>(true);

            return Ok(response);
        } // DeleteAsync
          
    } // DocumentRulesController
}