/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Application.Accounts;
using Domain.Accounts;
using Domain.Courses;
using Domain.Permissions;
using Domain.Roles;
using Domain.Terms;
using Domain.Users;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories.Accounts;
using Infrastructure.Security.Accounts;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Security;

public sealed class AccountCourseReaderTests
{
    [Fact]
    public async Task Courses_are_account_scoped_and_permission_revocation_is_enforced()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;

        await using var context = new LmsDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var root = NewAccount("Root");
        var other = NewAccount("Other");
        var user = new User { Name = "Admin", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var role = new Role { Name = "AccountAdmin", BaseRoleType = RoleBaseType.AccountAdmin, WorkflowState = RoleState.BuiltIn, RootAccount = root };
        var term = new EnrollmentTerm { Name = "Term", RootAccount = root };
        var otherTerm = new EnrollmentTerm { Name = "Other term", RootAccount = other };
        var visible = NewCourse("Visible", root, term);
        var deleted = NewCourse("Deleted", root, term);
        var unrelated = NewCourse("Other account", other, otherTerm);
        var mismatchedRoot = NewCourse("Mismatched root", root, term);
        mismatchedRoot.RootAccount = other;
        Assert.True(deleted.TryDelete(out _));

        context.AccountUsers.Add(new AccountUser { Account = root, User = user, Role = role });
        context.Courses.AddRange(visible, deleted, unrelated, mismatchedRoot);
        await context.SaveChangesAsync();

        var reader = new AccountCourseReader(context, new AccountDirectory(context), new AccountPermissionReader(context));
        var allowed = await reader.ListAsync(user.Id, root.Id, 0, 51, default);

        Assert.Equal(AccountCourseReadStatus.Success, allowed.Status);
        Assert.Equal(visible.Id, Assert.Single(allowed.Courses!).Id);
        Assert.Equal(AccountCourseReadStatus.NotFound, (await reader.ListAsync(user.Id, other.Id, 0, 51, default)).Status);
        Assert.Empty((await reader.ListAsync(user.Id, root.Id, visible.Id, 51, default)).Courses!);

        context.RoleOverrides.Add(new RoleOverride
        {
            Context = root,
            RootAccount = root,
            Role = role,
            Permission = AccountPermissions.ReadCourseList,
            Enabled = false,
            Locked = true
        });
        await context.SaveChangesAsync();

        var denied = await reader.ListAsync(user.Id, root.Id, 0, 51, default);
        Assert.Equal(AccountCourseReadStatus.Forbidden, denied.Status);
        Assert.Null(denied.Courses);
        await transaction.RollbackAsync();
    }

    private static Account NewAccount(string name) => new() { Name = name, Uuid = Guid.NewGuid().ToString("N") };

    private static Course NewCourse(string name, Account root, EnrollmentTerm term) => new()
    {
        Name = name,
        CourseCode = name,
        Uuid = Guid.NewGuid().ToString("N"),
        Account = root,
        RootAccount = root,
        EnrollmentTerm = term
    };
}
