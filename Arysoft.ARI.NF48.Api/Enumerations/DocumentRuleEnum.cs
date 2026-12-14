namespace Arysoft.ARI.NF48.Api.Enumerations
{
    public enum DocumentRuleOwnerType
    {
        Nothing,
        AuditCycleDocument,
        AuditDocument
    } // DocumentRuleOwnerType

    public enum DocumentRuleOrderType
    {
        Nothing,
        DocumentOwner,
        AuditCycleDocument,
        AuditDocument,
        Status,
        DocumentOwnerDesc,
        AuditCycleDocumentDesc,
        AuditDocumentDesc,
        StatusDesc
    } // DocumentRuleOrderType
}