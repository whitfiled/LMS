namespace Domain.Users;

public enum UserState
{
    PreRegistered = 1,
    PendingApproval = 2,
    CreationPending = 3,
    Registered = 4,
    Deleted = 5
}
