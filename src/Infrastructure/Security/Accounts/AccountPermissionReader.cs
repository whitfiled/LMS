/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Accounts;
using Domain.Accounts;
using Domain.Permissions;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Security.Accounts;

public sealed class AccountPermissionReader(LmsDbContext dbContext) : IAccountPermissionReader
{
    public async Task<bool> IsAllowedAsync(long userId, long accountId, string permission, long? roleId, CancellationToken cancellationToken)
    {
        if (userId <= 0 || accountId <= 0 || !AccountPermissions.IsSupported(permission))
            return false;

        if (!await dbContext.Users.AnyAsync(user => user.Id == userId && user.WorkflowState == UserState.Registered, cancellationToken))
            return false;

        var chain = new List<Account>();
        var visited = new HashSet<long>();
        long? currentId = accountId;

        while (currentId is long id)
        {
            if (id <= 0 || !visited.Add(id) || visited.Count > 128)
                return false;

            var account = await dbContext.Accounts.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

            if (account is null)
                return false;

            chain.Add(account);
            currentId = account.ParentAccountId;
        }

        chain.Reverse();
        var accountIds = chain.Select(account => account.Id).ToArray();
        var memberships = await dbContext.AccountUsers.AsNoTracking().Include(membership => membership.Role)
            .Where(membership => membership.UserId == userId && membership.WorkflowState == AccountUserState.Active &&
                                 accountIds.Contains(membership.AccountId) && (roleId == null || membership.RoleId == roleId))
            .ToListAsync(cancellationToken);

        if (memberships.Count == 0)
            return false;

        var roleIds = memberships.Select(membership => membership.RoleId).Distinct().ToArray();
        var overrides = await dbContext.RoleOverrides.AsNoTracking()
            .Where(item => roleIds.Contains(item.RoleId) && accountIds.Contains(item.ContextId) && item.Permission == permission)
            .ToListAsync(cancellationToken);

        return memberships.Any(membership => AccountPermissionResolver.IsAllowed(permission, membership.Role, membership.AccountId, chain, overrides));
    }
}
