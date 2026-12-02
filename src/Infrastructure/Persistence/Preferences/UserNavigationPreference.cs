/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Domain.Users;

namespace Infrastructure.Persistence.Preferences;

public sealed class UserNavigationPreference
{
    public long UserId { get; set; }
    public bool CollapseGlobalNav { get; set; }
    public User User { get; set; } = null!;
}
