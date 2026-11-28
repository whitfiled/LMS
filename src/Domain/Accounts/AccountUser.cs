using Domain.Roles;
using Domain.Users;

namespace Domain.Accounts;

public class AccountUser
{
    public long Id { get; private set; }
    public long AccountId { get; set; }
    public long UserId { get; set; }
    public long RoleId { get; set; }
    public AccountUserState WorkflowState { get; set; } = AccountUserState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account Account { get; set; } = null!;
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
