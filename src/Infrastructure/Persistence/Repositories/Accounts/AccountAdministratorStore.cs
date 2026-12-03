/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Application.Accounts;
using Contracts.Accounts;
using Domain.Accounts;
using Domain.Authentication;
using Domain.Permissions;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories.Accounts;

public sealed class AccountAdministratorStore(LmsDbContext dbContext, IAccountPermissionReader permissions) : IAccountAdministratorStore
{
    public async Task<AssignAdministratorResult> AssignAsync(long actorId, long accountId, long userId, long roleId,
        DateTimeOffset timestamp, CancellationToken cancellationToken)
    {
        var currentTransaction = dbContext.Database.CurrentTransaction;

        if (currentTransaction is not null && currentTransaction.GetDbTransaction().IsolationLevel != IsolationLevel.Serializable)
            throw new InvalidOperationException("Assigning an administrator requires a serializable transaction.");

        await using var transaction = currentTransaction is null
            ? await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
            : null;

        var hasSameRole = await dbContext.AccountUsers.AnyAsync(membership => membership.UserId == actorId &&
            membership.AccountId == accountId && membership.RoleId == roleId && membership.WorkflowState == AccountUserState.Active, cancellationToken);

        if (!hasSameRole || !await permissions.IsAllowedAsync(actorId, accountId, AccountPermissions.ManageAccountMemberships, roleId, cancellationToken))
            return new(AssignAdministratorStatus.Forbidden);

        var account = await dbContext.Accounts.SingleOrDefaultAsync(item => item.Id == accountId && item.WorkflowState == AccountState.Active, cancellationToken);

        if (account is null)
            return new(AssignAdministratorStatus.NotFound);

        var rootId = account.RootAccountId ?? account.Id;
        var userExists = await dbContext.Users.AnyAsync(user => user.Id == userId && user.WorkflowState == UserState.Registered, cancellationToken);
        var hasLogin = await dbContext.Pseudonyms.AnyAsync(login => login.UserId == userId && login.WorkflowState == PseudonymState.Active &&
            login.Account.WorkflowState == AccountState.Active &&
            (login.AccountId == rootId || login.Account.RootAccountId == rootId), cancellationToken);

        if (!userExists || !hasLogin)
            return new(AssignAdministratorStatus.NotFound);

        var existing = await dbContext.AccountUsers.Where(membership => membership.AccountId == accountId &&
            membership.UserId == userId && membership.RoleId == roleId).ToListAsync(cancellationToken);

        if (existing.Count > 1)
            return new(AssignAdministratorStatus.Rejected);

        var administrator = existing.SingleOrDefault();

        if (administrator is null)
        {
            administrator = new AccountUser { AccountId = accountId, UserId = userId, RoleId = roleId, CreatedAt = timestamp, UpdatedAt = timestamp };
            dbContext.AccountUsers.Add(administrator);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        else if (administrator.WorkflowState == AccountUserState.Deleted)
        {
            administrator.WorkflowState = AccountUserState.Active;
            administrator.UpdatedAt = timestamp;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);

        return new(AssignAdministratorStatus.Success, new AccountAdministratorResponse(administrator.Id, accountId, userId, roleId));
    }
}
