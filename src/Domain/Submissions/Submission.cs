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
    public SubmissionWorkflowState WorkflowState { get; set; } = SubmissionWorkflowState.Unsubmitted;
    public AbstractAssignment Assignment { get; set; } = null!;
    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public Account? RootAccount { get; set; }
    public Attachment? Attachment { get; set; }
    public Group? Group { get; set; }
    public QuizSubmission? QuizSubmission { get; set; }
    public GradingPeriod? GradingPeriod { get; set; }
    public CustomGradeStatus? CustomGradeStatus { get; set; }
}
