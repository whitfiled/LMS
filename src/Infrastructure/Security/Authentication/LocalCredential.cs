/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Domain.Authentication;

namespace Infrastructure.Security.Authentication;

public sealed class LocalCredential
{
    public long PseudonymId { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
    public int FailedAttempts { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }
    public Pseudonym Pseudonym { get; set; } = null!;
}
