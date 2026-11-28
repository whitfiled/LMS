namespace Domain.Enrollments;

public enum EnrollmentWorkflowState
{
    Invited = 1,
    CreationPending = 2,
    Active = 3,
    Deleted = 4,
    Rejected = 5,
    Completed = 6,
    Inactive = 7
}
