using Domain.Communication;

namespace Domain.Notifications;

public class NotificationPolicy
{
    public long Id { get; private set; }
    public long CommunicationChannelId { get; set; }
    public long NotificationId { get; set; }
    public required NotificationFrequency Frequency { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public CommunicationChannel CommunicationChannel { get; set; } = null!;
    public Notification Notification { get; set; } = null!;
}
