namespace Domain.Submissions;

public enum SubmissionWorkflowState
{
    Submitted = 1,
    Unsubmitted = 2,
    PendingReview = 3,
    Graded = 4,
    Deleted = 5
}
