/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Domain.Accounts;
using Domain.Roles;

namespace Domain.Permissions;

public class RoleOverride
{
    public long Id { get; private set; }
    public string? Permission { get; set; }
    public bool Enabled { get; set; } = true;
    public bool Locked { get; set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = "Account";
    public bool AppliesToSelf { get; set; } = true;
    public bool AppliesToDescendants { get; set; } = true;
    public long RoleId { get; set; }
    public long RootAccountId { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Account Context { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
}
