using Arysoft.ARI.NF48.Api.Enumerations;
using Arysoft.ARI.NF48.Api.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Arysoft.ARI.NF48.Api.Repositories
{
    public class DocumentRuleRepository : BaseRepository<DocumentRule>
    {
        /// <summary>
        /// Determines whether a document rule exists for the specified document type.
        /// </summary>
        /// <param name="ownerType">The document type owner.</param>
        /// <param name="auditCycleDocumentType">The audit cycle document type to evaluate.</param>
        /// <param name="auditDocumentType">The audit document type to evaluate.</param>
        /// <param name="exceptionID">The identifier of a document rule to exclude when it is not null or empty.</param>
        /// <returns>A task whose result is <see langword="true"/> when a matching document rule exists; otherwise, <see
        /// langword="false"/>.</returns>
        public async Task<bool> ExistDocumentRuleAsync(
            DocumentRuleOwnerType ownerType,
            AuditCycleDocumentType? auditCycleDocumentType,
            AuditDocumentType? auditDocumentType,
            Guid? exceptionID = null)
        {
            if (ownerType == DocumentRuleOwnerType.Nothing) return false;

            var response = _model
                .Where(m => 
                    m.DocumentOwnerType == ownerType &&
                    (m.Status == StatusType.Active || m.Status == StatusType.Inactive));

            if (ownerType == DocumentRuleOwnerType.AuditCycleDocument)
            {
                response = response
                    .Where(m => m.AuditCycleDocumentType == auditCycleDocumentType);
            }
            else if (ownerType == DocumentRuleOwnerType.AuditDocument)
            {
                response = response
                    .Where(m => m.AuditDocumentType == auditDocumentType);
            }

            if (exceptionID != null && exceptionID != Guid.Empty)
            {
                response = response.Where(m => m.ID != exceptionID);
            }

            return await response.AnyAsync();
        } // ExistDocumentRuleAsync
    } // DocumentRuleRepository
}