using Domain.Accounts;
using Domain.Enrollments;

namespace Domain.Roles;

public class Role
{
    public long Id { get; private set; }
    public long? AccountId { get; set; }
    public long? RootAccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public RoleBaseType BaseRoleType { get; set; } = RoleBaseType.NoPermissions;
    public RoleState WorkflowState { get; set; } = RoleState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account? Account { get; set; }
    public Account? RootAccount { get; set; }
    public ICollection<AccountUser> AccountUsers { get; } = new List<AccountUser>();

    public ICollection<Enrollment> Enrollments { get; } = new List<Enrollment>();
}
