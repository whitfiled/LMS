using Domain.Accounts;
using Domain.Assessments;
using Domain.Authentication;
using Domain.Communication;
using Domain.Enrollments;
using Domain.Groups;
using Domain.Modules;
using Domain.Quizzes;
using Domain.Submissions;

namespace Domain.Users;

public class User
{
    public long Id { get; private set; }
    public string Uuid { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? SortableName { get; set; }
    public string? Locale { get; set; }
    public string? TimeZone { get; set; }
    public string? Pronouns { get; set; }
    public UserState WorkflowState { get; set; } = UserState.PreRegistered;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<Pseudonym> Pseudonyms { get; } = new List<Pseudonym>();
    public ICollection<AccountUser> AccountUsers { get; } = new List<AccountUser>();

    public ICollection<Enrollment> Enrollments { get; } = new List<Enrollment>();

    public ICollection<CommunicationChannel> CommunicationChannels { get; } = new List<CommunicationChannel>();

    public ICollection<ContextModuleProgression> ContextModuleProgressions { get; } = new List<ContextModuleProgression>();

    public ICollection<Submission> Submissions { get; } = new List<Submission>();

    public ICollection<GroupMembership> GroupMemberships { get; } = new List<GroupMembership>();

    public ICollection<AssessmentQuestionBankUser> AssessmentQuestionBankUsers { get; } = new List<AssessmentQuestionBankUser>();

    public ICollection<QuizSubmission> QuizSubmissions { get; } = new List<QuizSubmission>();
}
