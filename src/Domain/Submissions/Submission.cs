using Domain.Accounts;
using Domain.Assignments;
using Domain.Courses;
using Domain.Files;
using Domain.Groups;
using Domain.Grading;
using Domain.Quizzes;
using Domain.Users;

namespace Domain.Submissions;

public class Submission
{
    public long Id { get; private set; }
    public long AssignmentId { get; set; }
    public long UserId { get; set; }
    public long CourseId { get; set; }
    public long? GroupId { get; set; }
    public long? GradingPeriodId { get; set; }
    public long? CustomGradeStatusId { get; set; }
    public long? QuizSubmissionId { get; set; }
    public long? RootAccountId { get; set; }
    public long? GraderId { get; set; }
    public long? AttachmentId { get; set; }
    public string? AttachmentIds { get; set; }
    public string? SubmissionType { get; set; }
    public string? Body { get; set; }
    public string? Url { get; set; }
    public int? Attempt { get; set; }
    public int? ExtraAttempts { get; set; }
    public string? Grade { get; set; }
    public double? Score { get; set; }
    public string? PublishedGrade { get; set; }
    public double? PublishedScore { get; set; }
    public string? Feedback { get; private set; }
    public string? PublishedFeedback { get; private set; }
    public double? StudentEnteredScore { get; set; }
    public bool? GradeMatchesCurrentSubmission { get; set; }
    public bool? Excused { get; set; }
    public bool? GradedAnonymously { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? GradedAt { get; set; }
    public DateTimeOffset? PostedAt { get; set; }
    public DateTimeOffset? CachedDueDate { get; set; }
    public string? LatePolicyStatus { get; set; }
    public decimal? PointsDeducted { get; set; }
    public long? SecondsLateOverride { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public SubmissionWorkflowState WorkflowState { get; private set; } = SubmissionWorkflowState.Unsubmitted;
    public AbstractAssignment Assignment { get; set; } = null!;
    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public Account? RootAccount { get; set; }
    public Attachment? Attachment { get; set; }
    public Group? Group { get; set; }
    public QuizSubmission? QuizSubmission { get; set; }
    public GradingPeriod? GradingPeriod { get; set; }
    public CustomGradeStatus? CustomGradeStatus { get; set; }

    internal void AcceptAttempt(int attempt, DateTimeOffset now)
    {
        Attempt = attempt;
        WorkflowState = SubmissionWorkflowState.Submitted;
        SubmittedAt = now;
        UpdatedAt = now;
        CreatedAt ??= now;
        PostedAt = null;
        PublishedScore = null;
        PublishedGrade = null;
        PublishedFeedback = null;
        Feedback = null;
        Grade = null;
        Score = null;
        GradedAt = null;
        GradeMatchesCurrentSubmission = false;
    }

    internal void AcceptGrade(double? score, string? grade, string? feedback, DateTimeOffset now)
    {
        Score = score;
        Grade = grade;
        Feedback = feedback;
        GradedAt = now;
        WorkflowState = SubmissionWorkflowState.Graded;
        PostedAt = null;
        PublishedScore = null;
        PublishedGrade = null;
        PublishedFeedback = null;
        GradeMatchesCurrentSubmission = false;
        UpdatedAt = now;
        CreatedAt ??= now;
    }

    internal void PublishGrade(DateTimeOffset now)
    {
        PublishedScore = Score;
        PublishedGrade = Grade;
        PublishedFeedback = Feedback;
        PostedAt = now;
        GradeMatchesCurrentSubmission = true;
        UpdatedAt = now;
    }

    internal void SetFeedback(string? feedback, DateTimeOffset now)
    {
        Feedback = feedback;
        UpdatedAt = now;
    }

    public bool TryDelete(DateTimeOffset now, out string error)
    {
        if (WorkflowState == SubmissionWorkflowState.Deleted)
        {
            error = "The submission is already deleted.";
            return false;
        }

        WorkflowState = SubmissionWorkflowState.Deleted;
        UpdatedAt = now;
        error = string.Empty;
        return true;
    }
}
