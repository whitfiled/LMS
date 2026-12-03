/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Domain.Accounts;
using Domain.Roles;

namespace Domain.Permissions;

public static class AccountPermissionResolver
{
    public static bool IsAllowed(string permission, Role role, long membershipAccountId,
        IReadOnlyList<Account> accountChain, IReadOnlyList<RoleOverride> overrides)
    {
        if (!AccountPermissions.IsSupported(permission) || accountChain.Count == 0 || role.Id <= 0 ||
            role.WorkflowState is not (RoleState.Active or RoleState.BuiltIn) ||
            role.BaseRoleType is not (RoleBaseType.AccountAdmin or RoleBaseType.AccountMembership))
            return false;

        var root = accountChain[0];
        var membershipIndex = -1;
        var accountIds = new HashSet<long>();

        for (var index = 0; index < accountChain.Count; index++)
        {
            var account = accountChain[index];

            if (account.Id <= 0 || !accountIds.Add(account.Id) || account.WorkflowState != AccountState.Active ||
                (index == 0 && (account.ParentAccountId is not null || account.RootAccountId is not null && account.RootAccountId != account.Id)) ||
                (index > 0 && (account.ParentAccountId != accountChain[index - 1].Id || account.RootAccountId != root.Id)))
                return false;

            if (account.Id == membershipAccountId)
                membershipIndex = index;
        }

        if (membershipIndex < 0 || (role.RootAccountId is not null && role.RootAccountId != root.Id) ||
            (role.AccountId is not null && !accountChain.Take(membershipIndex + 1).Any(account => account.Id == role.AccountId)))
            return false;

        var relevant = overrides.Where(item => item.RoleId == role.Id && item.Permission == permission).ToArray();

        if (relevant.Any(item => item.ContextType != "Account" || item.RootAccountId != root.Id ||
                                 !accountChain.Any(account => account.Id == item.ContextId) ||
                                 (!item.AppliesToSelf && !item.AppliesToDescendants)) ||
            relevant.GroupBy(item => item.ContextId).Any(group => group.Count() > 1))
            return false;

        var enabled = role.BaseRoleType == RoleBaseType.AccountAdmin;
        var appliesToSelf = enabled;
        var appliesToDescendants = enabled;
        long? overrideAccountId = null;
        var hitMembership = false;

        foreach (var account in accountChain)
        {
            var item = relevant.SingleOrDefault(candidate => candidate.ContextId == account.Id);

            if (item is not null)
            {
                overrideAccountId = account.Id;

                if (!hitMembership || !enabled)
                {
                    enabled = item.Enabled && (item.AppliesToSelf || item.AppliesToDescendants);
                    appliesToSelf = enabled && item.AppliesToSelf;
                    appliesToDescendants = enabled && item.AppliesToDescendants;
                }
            }
            else if (account.Id == accountChain[^1].Id && enabled)
            {
                if (!appliesToSelf && appliesToDescendants)
                    appliesToSelf = true;
                else if (appliesToSelf && !appliesToDescendants)
                    enabled = false;
            }

            hitMembership |= account.Id == membershipAccountId;

            if (item?.Locked == true || enabled && hitMembership)
                break;
        }

        return enabled && (overrideAccountId == accountChain[^1].Id ? appliesToSelf : appliesToDescendants);
    }
}
