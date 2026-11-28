using Domain.Authentication;
using Domain.Notifications;
using Domain.Users;

namespace Domain.Communication;

public class CommunicationChannel
{
    public long Id { get; private set; }
    public long UserId { get; set; }
    public long? PseudonymId { get; set; }
    public string Path { get; set; } = string.Empty;
    public CommunicationChannelType PathType { get; set; } = CommunicationChannelType.Email;
    public int Position { get; set; }
    public CommunicationChannelState WorkflowState { get; set; } = CommunicationChannelState.Unconfirmed;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public User User { get; set; } = null!;
    public Pseudonym? Pseudonym { get; set; }
    public ICollection<NotificationPolicy> NotificationPolicies { get; } = new List<NotificationPolicy>();

    public CommunicationChannelType EffectivePathType =>
        PathType == CommunicationChannelType.PersonalEmail
            ? CommunicationChannelType.Email
            : PathType;
}
