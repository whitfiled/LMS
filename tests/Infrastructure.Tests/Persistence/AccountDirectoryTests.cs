/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Domain.Accounts;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories.Accounts;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Persistence;

public sealed class AccountDirectoryTests
{
    [Fact]
    public async Task Only_active_direct_admin_memberships_can_see_active_accounts()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;

        await using var context = new LmsDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var admin = new User { Name = "Admin", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var other = new User { Name = "Other", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var visible = NewAccount("Visible");
        var unrelated = NewAccount("Unrelated");
        var deleted = NewAccount("Deleted");
        deleted.WorkflowState = AccountState.Deleted;
        var removed = NewAccount("Removed membership");
        var inactive = NewAccount("Inactive role");
        var memberOnly = NewAccount("Member only");
        var wrongRoleAccount = NewAccount("Mismatched role account");
        var builtInAccount = NewAccount("Built-in admin role");

        var adminRole = new Role { Name = "Admin", BaseRoleType = RoleBaseType.AccountAdmin, WorkflowState = RoleState.Active };
        var inactiveRole = new Role { Name = "Inactive", BaseRoleType = RoleBaseType.AccountAdmin, WorkflowState = RoleState.Inactive };
        var memberRole = new Role { Name = "Member", BaseRoleType = RoleBaseType.AccountMembership, WorkflowState = RoleState.Active };
        var scopedRole = new Role { Name = "Scoped", Account = visible, BaseRoleType = RoleBaseType.AccountAdmin, WorkflowState = RoleState.Active };
        var builtInRole = new Role { Name = "AccountAdmin", BaseRoleType = RoleBaseType.AccountAdmin, WorkflowState = RoleState.BuiltIn };

        context.AccountUsers.AddRange(
            new AccountUser { Account = visible, User = admin, Role = adminRole },
            new AccountUser { Account = unrelated, User = other, Role = adminRole },
            new AccountUser { Account = deleted, User = admin, Role = adminRole },
            new AccountUser { Account = removed, User = admin, Role = adminRole, WorkflowState = AccountUserState.Deleted },
            new AccountUser { Account = inactive, User = admin, Role = inactiveRole },
            new AccountUser { Account = memberOnly, User = admin, Role = memberRole },
            new AccountUser { Account = wrongRoleAccount, User = admin, Role = scopedRole },
            new AccountUser { Account = builtInAccount, User = admin, Role = builtInRole });

        await context.SaveChangesAsync();

        var directory = new AccountDirectory(context);
        var accounts = await directory.ListDirectAdminAccountsAsync(admin.Id, 0, 100, default);

        Assert.Equal(new[] { visible.Id, builtInAccount.Id }.Order(), accounts.Select(account => account.Id));
        Assert.NotNull(await directory.FindDirectAdminAccountAsync(admin.Id, visible.Id, default));
        Assert.Null(await directory.FindDirectAdminAccountAsync(admin.Id, unrelated.Id, default));
        Assert.Null(await directory.FindDirectAdminAccountAsync(other.Id, visible.Id, default));
        Assert.Empty(await directory.ListDirectAdminAccountsAsync(admin.Id, Math.Max(visible.Id, builtInAccount.Id), 100, default));

        await transaction.RollbackAsync();
    }

    private static Account NewAccount(string name) => new() { Name = name, Uuid = Guid.NewGuid().ToString("N") };
}
