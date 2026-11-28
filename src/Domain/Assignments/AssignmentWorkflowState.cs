namespace Domain.Assignments;

public enum AssignmentWorkflowState
{
    Published = 1,
    Unpublished = 2,
    Duplicating = 3,
    FailedToDuplicate = 4,
    Importing = 5,
    FailToImport = 6,
    Migrating = 7,
    FailedToMigrate = 8,
    Deleted = 9,
    OutcomeAlignmentCloning = 10,
    FailedToCloneOutcomeAlignment = 11
}
