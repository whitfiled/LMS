using Domain.Courses;
using Domain.Authentication;
using Domain.Enrollments;
using Domain.Grading;
using Domain.Roles;
using Domain.Terms;

namespace Domain.Accounts;

public class Account
{
    public long Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
    public long? ParentAccountId { get; set; }
    public long? RootAccountId { get; set; }
    public long? GradingStandardId { get; set; }
    public string? SisSourceId { get; set; }
    public string? DefaultLocale { get; set; }
    public string? DefaultTimeZone { get; set; }
    public AccountState WorkflowState { get; set; } = AccountState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account? ParentAccount { get; set; }
    public Account? RootAccount { get; set; }
    public ICollection<Account> SubAccounts { get; } = new List<Account>();
    public ICollection<Course> Courses { get; } = new List<Course>();
    public ICollection<EnrollmentTerm> EnrollmentTerms { get; } = new List<EnrollmentTerm>();

    public ICollection<AccountUser> AccountUsers { get; } = new List<AccountUser>();

    public ICollection<Pseudonym> Pseudonyms { get; } = new List<Pseudonym>();

    public ICollection<AuthenticationProvider> AuthenticationProviders { get; } = new List<AuthenticationProvider>();

    public ICollection<Role> Roles { get; } = new List<Role>();

    public ICollection<Enrollment> Enrollments { get; } = new List<Enrollment>();

    public GradingStandard? GradingStandard { get; set; }
    public ICollection<GradingPeriodGroup> GradingPeriodGroups { get; } = new List<GradingPeriodGroup>();
    public ICollection<CustomGradeStatus> CustomGradeStatuses { get; } = new List<CustomGradeStatus>();
}
