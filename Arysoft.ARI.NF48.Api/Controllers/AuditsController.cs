using Arysoft.ARI.NF48.Api.CustomEntities;
using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Exceptions;
using Arysoft.ARI.NF48.Api.Mappings;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;
using Arysoft.ARI.NF48.Api.QueryFilters;
using Arysoft.ARI.NF48.Api.Response;
using Arysoft.ARI.NF48.Api.Services;
using Arysoft.ARI.NF48.Api.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace Arysoft.ARI.NF48.Api.Controllers
{
    public class AuditsController : ApiController
    {
        private readonly AuditService _service;

        // CONSTRUCTOR

        public AuditsController()
        {
            _service = new AuditService();
        }

        // END POINTS

        [HttpGet]
        [ResponseType(typeof(ApiResponse<IEnumerable<AuditSummaryDto>>))]
        public async Task<IHttpActionResult> GetAudits([FromUri] AuditQueryFilters filters)
        {
            var items = await _service.Gets(filters);
            var organizationStandards = await _service.GetOrganizationStandardsForAuditsAsync(items);
            var itemDto = items
                .Select(i => {
                    var myOrganizationStandards = organizationStandards
                        .Where(os => os.OrganizationID == i.OrganizationID)
                        .ToList();
                    return i.ToSummaryDto(myOrganizationStandards);
                })
                .ToList();
            var response = new ApiResponse<IEnumerable<AuditSummaryDto>>(itemDto)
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
        } // GetAudits

        [ResponseType(typeof(ApiResponse<AuditDetailDto>))]
        public async Task<IHttpActionResult> GetAudit(Guid id)
        {
            var item = await _service.GetAsync(id)
                ?? throw new BusinessException("Item not found");
            var audits = new List<Audit> { item };
            var organizationStandards = await _service.GetOrganizationStandardsForAuditsAsync(audits);
            //var itemDto = await AuditMapping.AuditToItemDetailDto(item);
            var itemDto = item.ToDetailDto(organizationStandards);
            var response = new ApiResponse<AuditDetailDto>(itemDto);

            return Ok(response);
        } // GetAudit

        [HttpGet]
        [Route("api/Audits/has-auditor-an-audit")]
        [ResponseType(typeof(ApiResponse<bool>))]
        public async Task<IHttpActionResult> HasAuditorAnAudit(AuditorInAuditDto auditorInAuditDto)
        {
            var hasAudit = await _service.HasAuditorAnAudit(
                auditorInAuditDto.AuditorID,
                auditorInAuditDto.StartDate,
                auditorInAuditDto.EndDate,
                auditorInAuditDto.AuditExceptionID);
            var response = new ApiResponse<bool>(hasAudit);
            return Ok(response);
        } // GetHasAuditorAnAudit

        [HttpGet]
        [Route("api/Audits/has-standard-step-an-audit")]
        [ResponseType(typeof(ApiResponse<bool>))]
        public async Task<IHttpActionResult> HasStandardStepAnAudit(StandardStepInAuditCycleDto valuesDto)
        {
            var hasStandardStep = await _service.IsAnyStandardStepAuditInAuditCycle(
                valuesDto.AuditCycleID,
                valuesDto.StandardID,
                valuesDto.Step,
                valuesDto.AuditExceptionID
                );
            var response = new ApiResponse<bool>(hasStandardStep);
            return Ok(response);
        } // HasStandardStepAnAudit

        [HttpGet]
        [Route("api/Audits/next-audit")]
        [ResponseType(typeof(ApiResponse<AuditDetailDto>))]
        public async Task<IHttpActionResult> GetNextAudit([FromUri] NextAuditDto valuesDto)
        {
            var item = _service.GetNextAudit(
                valuesDto.OwnerID,
                valuesDto.InitialDate, 
                AuditNextAuditOwnerType.Auditor)
                ?? throw new BusinessException("Item not found");
            var audits = new List<Audit> { item };
            var organizationStandards = await _service.GetOrganizationStandardsForAuditsAsync(audits);
            var itemDto = item.ToDetailDto(organizationStandards);
            var response = new ApiResponse<AuditDetailDto>(itemDto);

            return Ok(response);
        } // GetNextAuditorAudit

        [HttpGet]
        [Route("api/Audits/in-month")]
        [ResponseType(typeof(ApiResponse<AuditDashboardAuditsInMonth>))]
        public async Task<IHttpActionResult> GetAuditsInMonth([FromUri] DateTime? value)
        {
            var auditSummary = await _service.GetAuditsInMonthAsync(value);
            var auditsInMonth = AuditMapping.ItemArrayToAuditsInMonth(auditSummary);
            var response = new ApiResponse<AuditDashboardAuditsInMonth>(auditsInMonth);

            return Ok(response);
        } // GetAuditsInMonth

        [HttpPost]
        [ResponseType(typeof(ApiResponse<AuditDetailDto>))]
        public async Task<IHttpActionResult> PostAudit([FromBody] AuditCreateDto itemCreateDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            var item = itemCreateDto.ToAudit(); 
            item = await _service.AddAsync(item);
            var audits = new List<Audit> { item };
            var organizationStandards = await _service.GetOrganizationStandardsForAuditsAsync(audits);

            var itemDto = item.ToDetailDto(organizationStandards);
            var response = new ApiResponse<AuditDetailDto>(itemDto);

            return Ok(response);
        } // PostAudit

        [HttpPut]
        [ResponseType(typeof(ApiResponse<AuditDetailDto>))]
        public async Task<IHttpActionResult> PutAudit(Guid id, [FromBody] AuditUpdateDto itemUpdateDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemUpdateDto.ID)
                throw new BusinessException("ID mismatch");

            var item = itemUpdateDto.ToAudit(); 
            item = await _service.UpdateAsync(item);
            var audits = new List<Audit> { item };
            var organizationStandards = await _service.GetOrganizationStandardsForAuditsAsync(audits);
            var itemDto = item.ToDetailDto(organizationStandards);
            var response = new ApiResponse<AuditDetailDto>(itemDto);

            return Ok(response);
        } // PutAudit

        [HttpDelete]
        [ResponseType(typeof(ApiResponse<bool>))]
        public async Task<IHttpActionResult> DeleteAudit(Guid id, [FromBody] AuditDeleteDto itemDelDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDelDto.ID)
                throw new BusinessException("ID mismatch");

            var item = itemDelDto.ToAudit();
            await _service.DeleteAsync(item);
            var response = new ApiResponse<bool>(true);

            return Ok(response);
        } // DeleteAudit

        // SITES

        [HttpPost]
        [Route("api/Audits/{id}/site")]
        public async Task<IHttpActionResult> AddSite(Guid id, [FromBody] AuditEditSiteDto itemDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDto.AuditID)
                throw new BusinessException("ID mismatch");
                        
            await _service.AddSiteAsync(itemDto.AuditID, itemDto.SiteID);
            var response = new ApiResponse<bool>(true);

            return Ok(response);
        } // AddSite

        [HttpDelete]
        [Route("api/Audits/{id}/site")] 
        public async Task<IHttpActionResult> DelSite(Guid id, [FromBody] AuditEditSiteDto itemDto)
        {
            if (!ModelState.IsValid)
                throw new BusinessException(Strings.GetModelStateErrors(ModelState));

            if (id != itemDto.AuditID)
                throw new BusinessException("ID mismatch");

            await _service.DelSiteAsync(itemDto.AuditID, itemDto.SiteID);
            var response = new ApiResponse<bool>(true);

            return Ok(response);
        } // DelSite
    }
}
