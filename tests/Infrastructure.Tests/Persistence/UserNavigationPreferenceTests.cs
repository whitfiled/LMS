/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Domain.Users;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Preferences;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Persistence;

public sealed class UserNavigationPreferenceTests
{
    [Fact]
    public async Task Preferences_persist_per_user_and_default_to_expanded()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;
        await using var context = new LmsDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var user = new User { Name = "Preference user", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var other = new User { Name = "Other user", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        context.Users.AddRange(user, other);
        await context.SaveChangesAsync();

        var store = new UserNavigationPreferenceStore(context);
        Assert.False(await store.GetCollapsedAsync(user.Id, default));
        await store.SetCollapsedAsync(user.Id, true, default);
        Assert.True(await store.GetCollapsedAsync(user.Id, default));
        Assert.False(await store.GetCollapsedAsync(other.Id, default));
        await store.SetCollapsedAsync(user.Id, false, default);
        Assert.False(await store.GetCollapsedAsync(user.Id, default));
        Assert.Equal(1, await context.Set<UserNavigationPreference>().CountAsync(preference => preference.UserId == user.Id));
        await transaction.RollbackAsync();
    }
}
