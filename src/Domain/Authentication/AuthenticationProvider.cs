using Domain.Accounts;

namespace Domain.Authentication;

public class AuthenticationProvider
{
    public long Id { get; private set; }
    public long AccountId { get; set; }
    public string AuthType { get; set; } = string.Empty;
    public int Position { get; set; }
    public AuthenticationProviderState WorkflowState { get; set; } = AuthenticationProviderState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account Account { get; set; } = null!;
    public ICollection<Pseudonym> Pseudonyms { get; } = new List<Pseudonym>();
}
