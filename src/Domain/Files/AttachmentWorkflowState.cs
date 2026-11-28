namespace Domain.Files;

public enum AttachmentWorkflowState
{
    PendingUpload = 1,
    Processing = 2,
    Processed = 3,
    Errored = 4,
    Deleted = 5,
    ToBeZipped = 6,
    Zipping = 7,
    Zipped = 8,
    Unattached = 9,
    UnattachedTemporary = 10
}
