/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Accounts;
using Contracts.Accounts;
using Domain.Accounts;
using Domain.Roles;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Accounts;

public sealed class AccountDirectory(LmsDbContext dbContext) : IAccountDirectory
{
    public async Task<IReadOnlyList<AccountSummary>> ListDirectAdminAccountsAsync(long userId, long afterId, int limit, CancellationToken cancellationToken) =>
        await VisibleAccounts(userId)
            .Where(account => account.Id > afterId)
            .OrderBy(account => account.Id)
            .Take(limit)
            .Select(account => new AccountSummary(account.Id, account.Name))
            .ToListAsync(cancellationToken);

    public Task<AccountSummary?> FindDirectAdminAccountAsync(long userId, long accountId, CancellationToken cancellationToken) =>
        VisibleAccounts(userId)
            .Where(account => account.Id == accountId)
            .Select(account => new AccountSummary(account.Id, account.Name))
            .SingleOrDefaultAsync(cancellationToken);

    private IQueryable<Account> VisibleAccounts(long userId) => dbContext.Accounts.AsNoTracking()
        .Where(account => account.WorkflowState == AccountState.Active &&
            dbContext.AccountUsers.Any(membership => membership.AccountId == account.Id &&
                membership.UserId == userId && membership.WorkflowState == AccountUserState.Active &&
                (membership.Role.WorkflowState == RoleState.Active || membership.Role.WorkflowState == RoleState.BuiltIn) &&
                (membership.Role.AccountId == null || membership.Role.AccountId == account.Id) &&
                (membership.Role.RootAccountId == null || membership.Role.RootAccountId == (account.RootAccountId ?? account.Id)) &&
                membership.Role.BaseRoleType == RoleBaseType.AccountAdmin));
}
