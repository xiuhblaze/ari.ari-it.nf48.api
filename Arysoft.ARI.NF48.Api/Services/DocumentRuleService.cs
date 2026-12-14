using Arysoft.ARI.NF48.Api.CustomEntities;
using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Exceptions;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.QueryFilters;
using Arysoft.ARI.NF48.Api.Repositories;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Arysoft.ARI.NF48.Api.Services
{
    public class DocumentRuleService : IDisposable
    {
        public readonly DocumentRuleRepository _repository;

        // CONSTRUCTOR

        public DocumentRuleService()
        { 
            _repository = new DocumentRuleRepository();
        } // DocumentRuleService

        // METHODS

        public async Task<PagedList<DocumentRule>> Gets(DocumentRuleQueryFilters filters)
        {
            var items = _repository.Query();

            // Filters

            if (!string.IsNullOrEmpty(filters.Text))
            { 
                var text = filters.Text.ToLower().Trim();
                items = items.Where(i => 
                    i.Description != null && i.Description.ToLower().Contains(text)
                );
            }

            if (filters.Status.HasValue && filters.Status != StatusType.Nothing)
            {
                items = items.Where(e => e.Status == filters.Status);
            }
            else
            {
                if (filters.IncludeDeleted == null) filters.IncludeDeleted = false;
                items = (bool)filters.IncludeDeleted
                    ? items.Where(e => e.Status != StatusType.Nothing)
                    : items.Where(e => e.Status != StatusType.Nothing && e.Status != StatusType.Deleted);
            }

            // Order

            switch (filters.Order)
            {
                case DocumentRuleOrderType.DocumentOwner:
                    items = items.OrderBy(i => i.DocumentOwnerType)
                        .ThenBy(i => i.AuditCycleDocumentType)
                        .ThenBy(i => i.AuditDocumentType);
                    break;
                case DocumentRuleOrderType.AuditCycleDocument:
                    items = items
                        .OrderBy(i => i.AuditCycleDocumentType)
                        .ThenBy(i => i.AuditDocumentType);
                    break;
                case DocumentRuleOrderType.AuditDocument:
                    items = items
                        .OrderBy(i => i.AuditDocumentType)
                        .ThenBy(i => i.AuditCycleDocumentType);
                    break;
                case DocumentRuleOrderType.Status:
                    items = items.OrderBy(i => i.Status)
                        .ThenBy(i => i.AuditCycleDocumentType)
                        .ThenBy(i => i.AuditDocumentType);
                    break;
                case DocumentRuleOrderType.DocumentOwnerDesc:
                    items = items.OrderByDescending(i => i.DocumentOwnerType)
                        .ThenByDescending(i => i.AuditCycleDocumentType)
                        .ThenByDescending(i => i.AuditDocumentType);
                    break;
                case DocumentRuleOrderType.AuditCycleDocumentDesc:
                    items = items.OrderByDescending(i => i.AuditCycleDocumentType)
                        .ThenByDescending(i => i.AuditDocumentType);
                    break;
                case DocumentRuleOrderType.AuditDocumentDesc:
                    items = items.OrderByDescending(i => i.AuditDocumentType)
                        .ThenByDescending(i => i.AuditCycleDocumentType);
                    break;
                case DocumentRuleOrderType.StatusDesc:
                    items = items.OrderByDescending(i => i.Status)
                        .ThenByDescending(i => i.AuditCycleDocumentType)
                        .ThenByDescending(i => i.AuditDocumentType);
                    break;
                default:
                    items = items.OrderBy(i => i.DocumentOwnerType)
                        .ThenBy(i => i.AuditCycleDocumentType)
                        .ThenBy(i => i.AuditDocumentType);
                    break;
            }

            // Pagination (SQL)
            var pagedItems = PagedList<DocumentRule>
                .Create(items, filters.PageNumber, filters.PageSize);

            return pagedItems;
        } // Gets

        public async Task<DocumentRule> GetAsync(Guid id)
        {
            return await _repository.GetAsync(id);
        } // GetAsync

        public async Task<DocumentRule> CreateAsync(DocumentRule item)
        {
            // Validations

            if (item.DocumentOwnerType == DocumentRuleOwnerType.Nothing)
                throw new BusinessException("The owner type is not valid");

            // Assigning values

            item.ID = Guid.NewGuid();
            //item.DocumentOwnerType = item.DocumentOwnerType;
            item.Status = StatusType.Nothing;
            item.Created = DateTime.UtcNow;
            item.Updated = DateTime.UtcNow;

            // Execute queries

            try
            {
                await _repository.DeleteTmpByUserAsync(item.UpdatedUser);
                _repository.Add(item);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException(
                    $"DocumentRuleService.CreateAsync: {ex.Message}",
                    HttpStatusCode.InternalServerError,
                    ex);
            }

            return item;
        } // CreateAsync

        public async Task<DocumentRule> UpdateAsync(DocumentRule item)
        {
            var foundItem = await _repository.GetAsync(item.ID)
                ?? throw new BusinessException("Document Rule to update not found");

            // Validations

            if (foundItem.Status == StatusType.Nothing) // Si es nuevo...
            {
                foundItem.DocumentOwnerType = item.DocumentOwnerType;
            }

            // Validar que el tipo de documento sea valido
            switch (foundItem.DocumentOwnerType)
            {
                case DocumentRuleOwnerType.AuditCycleDocument:
                    if (item.AuditCycleDocumentType == null
                        || item.AuditCycleDocumentType == AuditCycleDocumentType.Nothing)
                        throw new BusinessException("The Audit Cycle Document Type is not valid");
                    break;
                case DocumentRuleOwnerType.AuditDocument:
                    if (item.AuditDocumentType == null
                        || item.AuditDocumentType == AuditDocumentType.Nothing)
                        throw new BusinessException("The Audit Document Type is not valid");
                    break;
            }
            
            // Validar que un tipo de documento no exista duplicado
            if (await _repository.ExistDocumentRuleAsync(
                    foundItem.DocumentOwnerType.Value,
                    item.AuditCycleDocumentType,
                    item.AuditDocumentType, 
                    item.ID))
                throw new BusinessException("The rule for this Document Type already exist");

            // Assigning values

            foundItem.Description = item.Description;
            foundItem.AuditCycleDocumentType = item.AuditCycleDocumentType ?? AuditCycleDocumentType.Nothing;
            foundItem.AuditDocumentType = item.AuditDocumentType ?? AuditDocumentType.Nothing;
            foundItem.WarningDays = item.WarningDays;
            foundItem.CriticalDays = item.CriticalDays;
            foundItem.IsRequired = item.IsRequired;
            foundItem.Status = foundItem.Status == StatusType.Nothing && item.Status == StatusType.Nothing
                ? StatusType.Active
                : item.Status != StatusType.Nothing
                    ? item.Status
                    : foundItem.Status;
            foundItem.Updated = DateTime.UtcNow;
            foundItem.UpdatedUser = item.UpdatedUser;

            // Execute queries

            try
            {
                _repository.Update(foundItem);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"DocumentRuleService.UpdateAsync: {ex.Message}");
            }

            return foundItem;
        } // UpdateAsync

        public async Task DeleteAsync(DocumentRule item)
        {
            var foundItem = await _repository.GetAsync(item.ID)
                ?? throw new BusinessException("Audit Document Rule to delete not found");

            if (foundItem.Status == StatusType.Deleted)
            {
                _repository.Delete(foundItem);
            }
            else
            {
                foundItem.Status = foundItem.Status == StatusType.Active
                    ? StatusType.Inactive
                    : StatusType.Deleted;
                foundItem.Updated = DateTime.UtcNow;
                foundItem.UpdatedUser = item.UpdatedUser;

                _repository.Update(foundItem);
            }

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException(
                    $"DocumentRuleService.DeleteAsync: {ex.Message}",
                    HttpStatusCode.InternalServerError,
                    ex);
            }
        } // DeleteAsync

        // DISPOSE

        public void Dispose()
        {
            _repository.Dispose();
        } // Dispose
    }
}