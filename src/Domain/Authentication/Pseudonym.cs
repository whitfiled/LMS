using Domain.Accounts;
using Domain.Communication;
using Domain.Enrollments;
using Domain.Users;

namespace Domain.Authentication;

public class Pseudonym
{
    public long Id { get; private set; }
    public long UserId { get; set; }
    public long AccountId { get; set; }
    public long? AuthenticationProviderId { get; set; }
    public string UniqueId { get; set; } = string.Empty;
    public string? SisUserId { get; set; }
    public string? IntegrationId { get; set; }
    public string? DeclaredUserType { get; set; }
    public PseudonymState WorkflowState { get; set; } = PseudonymState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public User User { get; set; } = null!;
    public Account Account { get; set; } = null!;
    public AuthenticationProvider? AuthenticationProvider { get; set; }

    public ICollection<Enrollment> SisEnrollments { get; } = new List<Enrollment>();

    public long? CommunicationChannelId { get; set; }

    public long? SisCommunicationChannelId { get; set; }

    public CommunicationChannel? CommunicationChannel { get; set; }

    public CommunicationChannel? SisCommunicationChannel { get; set; }

    public ICollection<CommunicationChannel> CommunicationChannels { get; } = new List<CommunicationChannel>();
}
