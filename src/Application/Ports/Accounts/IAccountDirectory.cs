/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Contracts.Accounts;

namespace Application.Accounts;

public interface IAccountDirectory
{
    Task<IReadOnlyList<AccountSummary>> ListDirectAdminAccountsAsync(long userId, long afterId, int limit, CancellationToken cancellationToken);

    Task<AccountSummary?> FindDirectAdminAccountAsync(long userId, long accountId, CancellationToken cancellationToken);
}
