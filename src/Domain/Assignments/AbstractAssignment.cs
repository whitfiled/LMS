using Domain.Accounts;
using Domain.Groups;
using Domain.Grading;
using Domain.Quizzes;
using Domain.Submissions;
using Domain.Validation;

namespace Domain.Assignments;

public abstract class AbstractAssignment
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long RootAccountId { get; set; }
    public long? AssignmentGroupId { get; set; }
    public long? GroupCategoryId { get; set; }
    /// <summary>
    /// Selected grading standard; zero can represent the built-in scheme
    /// without referencing a persisted grading-standard row.
    /// </summary>
    public long? GradingStandardId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? Position { get; set; }
    public DateTimeOffset? DueAt { get; set; }
    public DateTimeOffset? UnlockAt { get; set; }
    public DateTimeOffset? LockAt { get; set; }
    public double? PointsPossible { get; set; }
    public string GradingType { get; set; } = "points";
    public string SubmissionTypes { get; set; } = "none";
    public int? AllowedAttempts { get; set; }
    public bool AllDay { get; set; }
    public DateOnly? AllDayDate { get; set; }
    public string? TimeZoneEdited { get; set; }
    public bool PeerReviews { get; set; }
    public bool AutomaticPeerReviews { get; set; }
    public bool PeerReviewsAssigned { get; set; }
    public int? PeerReviewCount { get; set; } = 0;
    public DateTimeOffset? PeerReviewsDueAt { get; set; }
    public bool AnonymousPeerReviews { get; set; }
    public bool GradeGroupStudentsIndividually { get; set; }
    public bool OnlyVisibleToOverrides { get; set; }
    public bool OmitFromFinalGrade { get; set; }
    public bool HideInGradebook { get; set; }
    public bool PostToSis { get; set; }
    public string? SisSourceId { get; set; }
    public string? IntegrationId { get; set; }
    public string? MigrationId { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public AssignmentWorkflowState WorkflowState { get; private set; } = AssignmentWorkflowState.Published;
    public Account RootAccount { get; set; } = null!;
    public GradingStandard? GradingStandard { get; set; }
    public PostPolicy? PostPolicy { get; set; }
    public AssignmentGroup? AssignmentGroup { get; set; }
    public GroupCategory? GroupCategory { get; set; }
    public Quiz? Quiz { get; set; }
    public ICollection<string> AllowedExtensions { get; } = new List<string>();
    public ICollection<Submission> Submissions { get; } = new List<Submission>();

    public DomainValidationResult Validate() => GradingValidation.ValidateAssignment(this);

    public bool TryPublish(out string error)
    {
        if (WorkflowState != AssignmentWorkflowState.Unpublished)
        {
            error = "Only unpublished assignments can be published.";
            return false;
        }

        var validation = Validate();
        if (!validation.IsValid)
        {
            error = validation.Errors[0];
            return false;
        }

        WorkflowState = AssignmentWorkflowState.Published;
        error = string.Empty;
        return true;
    }

    public bool TryUnpublish(out string error)
    {
        if (WorkflowState != AssignmentWorkflowState.Published)
        {
            error = "Only published assignments can be unpublished.";
            return false;
        }

        if (Submissions.Any(submission => submission.WorkflowState != SubmissionWorkflowState.Deleted &&
            (submission.Attempt is > 0 || submission.SubmittedAt.HasValue)))
        {
            error = "Assignments with student work cannot be unpublished.";
            return false;
        }

        WorkflowState = AssignmentWorkflowState.Unpublished;
        error = string.Empty;
        return true;
    }

    public bool TryDelete(out string error)
    {
        if (WorkflowState == AssignmentWorkflowState.Deleted)
        {
            error = "The assignment is already deleted.";
            return false;
        }

        WorkflowState = AssignmentWorkflowState.Deleted;
        error = string.Empty;
        return true;
    }
}
