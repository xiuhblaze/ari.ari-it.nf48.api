using Arysoft.ARI.NF48.Api.CustomEntities;
using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Exceptions;
using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.QueryFilters;
using Arysoft.ARI.NF48.Api.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Arysoft.ARI.NF48.Api.Services
{
    public class AuditStatusHistoryService : IDisposable
    {
        public readonly AuditStatusHistoryRepository _repository;

        // CONSTRUCTOR

        public AuditStatusHistoryService()
        {
            _repository = new AuditStatusHistoryRepository();
        } // AuditStatusHistoryRepository

        // METHODS

        public async Task<PagedList<AuditStatusHistory>> Gets(AuditStatusHistoryQueryFilters filters)
        {
            var items = _repository.Query();

            // Filters

            if (filters.Status.HasValue && filters.Status != StatusType.Nothing)
            {
                items = items.Where(i => i.Status == filters.Status);
            }

            // Order

            switch (filters.Order)
            {
                case AuditStatusHistoryOrderType.Updated:
                    items = items.OrderBy(i => i.Updated);
                    break;
                case AuditStatusHistoryOrderType.Status:
                    items = items.OrderBy(i => i.Status);
                    break;
                case AuditStatusHistoryOrderType.UpdatedDesc:
                    items = items.OrderByDescending(i => i.Updated);
                    break;
                case AuditStatusHistoryOrderType.StatusDesc:
                    items = items.OrderByDescending(i => i.Status);
                    break;
                default:
                    items = items.OrderByDescending(i => i.Updated);
                    break;
            }

            var pagedItems = PagedList<AuditStatusHistory>
                .Create(items, filters.PageNumber, filters.PageSize);

            return pagedItems;
        } // Gets

        public async Task<AuditStatusHistory> GetAsync(Guid id)
        { 
            return await _repository.GetAsync(id);
        } // GetAsync

        //public async Task<AuditStatusHistory> CreateAsync(AuditStatusHistory item)
        //{
        //    // Validations

        //    // 1. Validar que exista la auditoria en base a AuditID
        //    // 2. Que OldStatus y NewStatus no sea el mismo
        //    if (item.OldStatus == item.NewStatus)
        //        throw new BusinessException("The status cannot be the same");
        //    // 3. Posibilidad de validar que OldStatus y NewStatus sea un paso valido

        //    // Assigning values

        //    item.ID = Guid.NewGuid();
        //    item.Status = StatusType.Active;
        //    item.Created = DateTime.UtcNow;
        //    item.Updated = DateTime.UtcNow;

        //    // Execute queries

        //    try
        //    {
        //        _repository.Add(item);
        //        await _repository.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new BusinessException(
        //            $"AuditStatusHistoryService.CreateAsync: {ex.Message}",
        //            HttpStatusCode.InternalServerError,
        //            ex);
        //    }

        //    return item;
        //} // CreateAsync

        public async Task<AuditStatusHistory> UpdateAsync(AuditStatusHistory item)
        {
            var foundItem = await _repository.GetAsync(item.ID)
                ?? throw new BusinessException("Audit Status History to update not found");

            // Validations

            // Assigning values

            foundItem.Comments = item.Comments;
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
                throw new BusinessException($"AuditStatusHistoryService.UpdateAsync: {ex.Message}");
            }

            return foundItem;
        } // UpdateAsync

        //public async Task DeleteAsync(AuditStatusHistory item)
        //{
        //    var foundItem = await _repository.GetAsync(item.ID)
        //        ?? throw new BusinessException("Audit Status History to delete not found");

        //    if (foundItem.Status == StatusType.Deleted)
        //    {
        //        _repository.Delete(foundItem);
        //    }
        //    else
        //    {
        //        foundItem.Status = foundItem.Status == StatusType.Active
        //            ? StatusType.Inactive
        //            : StatusType.Deleted;
        //        foundItem.Updated = DateTime.UtcNow;
        //        foundItem.UpdatedUser = item.UpdatedUser;

        //        _repository.Update(foundItem);
        //    }

        //    try
        //    {
        //        await _repository.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new BusinessException(
        //            $"AuditStatusHistoryService.DeleteAsync: {ex.Message}",
        //            HttpStatusCode.InternalServerError,
        //            ex);
        //    }
        //} // DeleteAsync

        // DISPOSE

        public void Dispose()
        {
            _repository.Dispose();
        } // Dispose
    }
}