/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Contracts.Accounts;

namespace Application.Accounts;

public enum AssignAdministratorStatus
{
    Success,
    Forbidden,
    NotFound,
    Rejected
}

public sealed record AssignAdministratorResult(AssignAdministratorStatus Status, AccountAdministratorResponse? Administrator = null);

public interface IAccountAdministratorStore
{
    Task<AssignAdministratorResult> AssignAsync(long actorId, long accountId, long userId, long roleId,
        DateTimeOffset timestamp, CancellationToken cancellationToken);
}
