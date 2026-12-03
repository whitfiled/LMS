/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Application.Accounts;
using Domain.Accounts;
using Domain.Authentication;
using Domain.Permissions;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories.Accounts;
using Infrastructure.Security.Accounts;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Security;

public sealed class AccountAdministratorStoreTests
{
    [Fact]
    public async Task Assignment_is_authorized_by_role_and_locked_overrides_and_can_reactivate_existing_membership()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;

        await using var context = new LmsDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var root = new Account { Name = "Root", Uuid = Guid.NewGuid().ToString("N") };
        var child = new Account { Name = "Child", Uuid = Guid.NewGuid().ToString("N"), ParentAccount = root, RootAccount = root };
        var actor = new User { Name = "Actor", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var target = new User { Name = "Target", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var outsider = new User { Name = "Outsider", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var parentAdmin = new User { Name = "Parent admin", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var role = new Role { Name = "AccountAdmin", BaseRoleType = RoleBaseType.AccountAdmin, WorkflowState = RoleState.BuiltIn, RootAccount = root };
        var otherRole = new Role { Name = "Other", BaseRoleType = RoleBaseType.AccountAdmin, WorkflowState = RoleState.Active, Account = root, RootAccount = root };
        context.AccountUsers.Add(new AccountUser { Account = child, User = actor, Role = role });
        context.AccountUsers.Add(new AccountUser { Account = root, User = parentAdmin, Role = role });
        context.Pseudonyms.Add(new Pseudonym { Account = root, User = target, UniqueId = "target-" + Guid.NewGuid().ToString("N") });
        context.Users.Add(outsider);
        context.Roles.Add(otherRole);
        await context.SaveChangesAsync();

        var permission = new RoleOverride
        {
            Context = root,
            RootAccount = root,
            Role = role,
            Permission = AccountPermissions.ManageAccountMemberships,
            Enabled = false,
            Locked = true,
            AppliesToSelf = false
        };
        context.RoleOverrides.Add(permission);
        await context.SaveChangesAsync();
        await context.Entry(permission).ReloadAsync();
        Assert.False(permission.Enabled);
        Assert.False(permission.AppliesToSelf);

        var reader = new AccountPermissionReader(context);
        var store = new AccountAdministratorStore(context, reader);
        var timestamp = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);

        Assert.False(await reader.IsAllowedAsync(actor.Id, child.Id, AccountPermissions.ManageAccountMemberships, role.Id, default));
        Assert.Equal(AssignAdministratorStatus.Forbidden, (await store.AssignAsync(actor.Id, child.Id, target.Id, role.Id, timestamp, default)).Status);
        Assert.Equal(AssignAdministratorStatus.Forbidden, (await store.AssignAsync(actor.Id, child.Id, target.Id, otherRole.Id, timestamp, default)).Status);
        Assert.Equal(AssignAdministratorStatus.Forbidden, (await store.AssignAsync(outsider.Id, child.Id, target.Id, role.Id, timestamp, default)).Status);
        Assert.False(await context.AccountUsers.AnyAsync(item => item.UserId == target.Id));

        permission.Enabled = true;
        permission.Locked = false;
        await context.SaveChangesAsync();

        Assert.True(await reader.IsAllowedAsync(actor.Id, child.Id, AccountPermissions.ManageAccountMemberships, role.Id, default));
        Assert.True(await reader.IsAllowedAsync(parentAdmin.Id, child.Id, AccountPermissions.ManageAccountMemberships, role.Id, default));
        Assert.False(await reader.IsAllowedAsync(parentAdmin.Id, root.Id, AccountPermissions.ManageAccountMemberships, role.Id, default));
        Assert.Equal(AssignAdministratorStatus.Forbidden, (await store.AssignAsync(parentAdmin.Id, child.Id, target.Id, role.Id, timestamp, default)).Status);
        Assert.Equal(AssignAdministratorStatus.NotFound, (await store.AssignAsync(actor.Id, child.Id, outsider.Id, role.Id, timestamp, default)).Status);
        Assert.False(await context.AccountUsers.AnyAsync(item => item.UserId == outsider.Id));
        var created = await store.AssignAsync(actor.Id, child.Id, target.Id, role.Id, timestamp, default);
        Assert.Equal(AssignAdministratorStatus.Success, created.Status);
        Assert.Equal(timestamp, (await context.AccountUsers.SingleAsync(item => item.Id == created.Administrator!.Id)).CreatedAt);

        actor.WorkflowState = UserState.Deleted;
        await context.SaveChangesAsync();
        Assert.Equal(AssignAdministratorStatus.Forbidden, (await store.AssignAsync(actor.Id, child.Id, target.Id, role.Id, timestamp, default)).Status);
        actor.WorkflowState = UserState.Registered;
        await context.SaveChangesAsync();

        var repeated = await store.AssignAsync(actor.Id, child.Id, target.Id, role.Id, timestamp.AddMinutes(1), default);
        Assert.Equal(created.Administrator!.Id, repeated.Administrator!.Id);
        Assert.Equal(1, await context.AccountUsers.CountAsync(item => item.UserId == target.Id));

        var membership = await context.AccountUsers.SingleAsync(item => item.Id == created.Administrator.Id);
        membership.WorkflowState = AccountUserState.Deleted;
        await context.SaveChangesAsync();

        var restored = await store.AssignAsync(actor.Id, child.Id, target.Id, role.Id, timestamp.AddMinutes(2), default);
        Assert.Equal(created.Administrator.Id, restored.Administrator!.Id);
        Assert.Equal(AccountUserState.Active, membership.WorkflowState);
        Assert.Equal(timestamp.AddMinutes(2), membership.UpdatedAt);
        await transaction.RollbackAsync();
    }
}
