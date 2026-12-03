/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Domain.Accounts;
using Domain.Permissions;
using Domain.Roles;
using Xunit;

namespace Domain.Tests.Permissions;

public sealed class AccountPermissionResolverTests
{
    [Fact]
    public void Default_admin_permission_inherits_to_descendants_but_unknown_permissions_are_denied()
    {
        var root = Account(1, null, null);
        var child = Account(2, 1, 1);
        var role = Role(10, RoleBaseType.AccountAdmin);

        Assert.True(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root, child], []));
        Assert.False(AccountPermissionResolver.IsAllowed("unknown", role, 1, [root, child], []));
    }

    [Fact]
    public void Course_list_permission_defaults_to_admin_and_honors_explicit_denial()
    {
        var root = Account(1, null, null);
        var admin = Role(10, RoleBaseType.AccountAdmin);
        var member = Role(10, RoleBaseType.AccountMembership);
        var denied = Override(1, enabled: false);
        denied.Permission = AccountPermissions.ReadCourseList;

        Assert.True(AccountPermissionResolver.IsAllowed(AccountPermissions.ReadCourseList, admin, 1, [root], []));
        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ReadCourseList, member, 1, [root], []));
        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ReadCourseList, admin, 1, [root], [denied]));
    }

    [Fact]
    public void Locked_parent_denial_cannot_be_overridden_by_child()
    {
        var root = Account(1, null, null);
        var child = Account(2, 1, 1);
        var role = Role(10, RoleBaseType.AccountMembership);
        var parentDeny = Override(1, enabled: false, locked: true);
        var childAllow = Override(2, enabled: true);

        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 2, [root, child], [parentDeny, childAllow]));
    }

    [Fact]
    public void Explicit_scope_controls_self_and_descendant_access()
    {
        var root = Account(1, null, null);
        var child = Account(2, 1, 1);
        var role = Role(10, RoleBaseType.AccountMembership);
        var descendantsOnly = Override(1, enabled: true, self: false, descendants: true);
        var selfOnly = Override(1, enabled: true, self: true, descendants: false);

        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root], [descendantsOnly]));
        Assert.True(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root, child], [descendantsOnly]));
        Assert.True(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root], [selfOnly]));
        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root, child], [selfOnly]));
    }

    [Fact]
    public void Invalid_chain_duplicate_override_and_cross_root_role_fail_closed()
    {
        var root = Account(1, null, null);
        var child = Account(2, 99, 1);
        var role = Role(10, RoleBaseType.AccountAdmin);

        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root, child], []));
        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root, Account(1, 1, 1)], []));
        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root], [Override(1, true), Override(1, false)]));

        role.RootAccountId = 99;
        Assert.False(AccountPermissionResolver.IsAllowed(AccountPermissions.ManageAccountMemberships, role, 1, [root], []));
    }

    private static Account Account(long id, long? parent, long? root)
    {
        var account = new Account { ParentAccountId = parent, RootAccountId = root };
        typeof(Account).GetProperty(nameof(Domain.Accounts.Account.Id))!.SetValue(account, id);
        return account;
    }

    private static Role Role(long id, RoleBaseType type)
    {
        var role = new Role { BaseRoleType = type };
        typeof(Role).GetProperty(nameof(Domain.Roles.Role.Id))!.SetValue(role, id);
        return role;
    }

    private static RoleOverride Override(long accountId, bool enabled, bool locked = false, bool self = true, bool descendants = true) => new()
    {
        ContextId = accountId,
        RootAccountId = 1,
        RoleId = 10,
        Permission = AccountPermissions.ManageAccountMemberships,
        Enabled = enabled,
        Locked = locked,
        AppliesToSelf = self,
        AppliesToDescendants = descendants
    };
}
