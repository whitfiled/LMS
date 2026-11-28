namespace Domain.Notifications;

public class Notification
{
    public long Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Subject { get; set; } = "No Subject";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<NotificationPolicy> NotificationPolicies { get; } = new List<NotificationPolicy>();
}
