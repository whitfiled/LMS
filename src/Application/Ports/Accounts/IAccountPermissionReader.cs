/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Application.Accounts;

public interface IAccountPermissionReader
{
    Task<bool> IsAllowedAsync(long userId, long accountId, string permission, long? roleId, CancellationToken cancellationToken);
}
