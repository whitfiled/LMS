/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Domain.Accounts;
using Domain.Authentication;
using Domain.Users;
using Infrastructure.Persistence;
using Infrastructure.Security.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Persistence;

public sealed class LocalCredentialTests
{
    [Fact]
    public async Task Development_login_graph_can_be_saved_together()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;
        await using var context = new LmsDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync();
        var account = new Account { Name = "Development account", Uuid = Guid.NewGuid().ToString("N") };
        var user = new User { Name = "Development user", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var login = new Pseudonym { Account = account, User = user, UniqueId = "dev-login" };
        var credential = new LocalCredential { Pseudonym = login };
        credential.PasswordHash = new PasswordHasher<LocalCredential>().HashPassword(credential, "test-passphrase-42");

        context.LocalCredentials.Add(credential);
        await context.SaveChangesAsync();

        Assert.True(login.Id > 0);
        Assert.Equal(login.Id, credential.PseudonymId);
        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task Login_is_account_scoped_and_lockout_expires_without_storing_plaintext()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;
        await using var context = new LmsDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var account = new Account { Name = "Test account", Uuid = Guid.NewGuid().ToString("N") };
        var otherAccount = new Account { Name = "Other test account", Uuid = Guid.NewGuid().ToString("N") };
        var user = new User { Name = "Test user", Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered };
        var login = new Pseudonym { Account = account, User = user, UniqueId = "test-login" };
        context.Pseudonyms.Add(login);
        context.Accounts.Add(otherAccount);
        await context.SaveChangesAsync();

        const string password = "test-passphrase-42";
        var hasher = new PasswordHasher<LocalCredential>();
        var credential = new LocalCredential { PseudonymId = login.Id };
        credential.PasswordHash = hasher.HashPassword(credential, password);
        context.LocalCredentials.Add(credential);
        await context.SaveChangesAsync();

        var clock = new TestClock();
        var verifier = new LocalCredentialVerifier(context, hasher, clock);
        Assert.DoesNotContain(password, credential.PasswordHash);
        Assert.Null(await verifier.VerifyAsync(otherAccount.Id, login.UniqueId, password, CancellationToken.None));
        Assert.Equal(user.Id, (await verifier.VerifyAsync(account.Id, login.UniqueId, password, CancellationToken.None))!.UserId);

        for (var attempt = 0; attempt < 5; attempt++)
            Assert.Null(await verifier.VerifyAsync(account.Id, login.UniqueId, "wrong-password", CancellationToken.None));

        Assert.NotNull(credential.LockedUntil);
        Assert.Null(await verifier.VerifyAsync(account.Id, login.UniqueId, password, CancellationToken.None));
        clock.Now = clock.Now.AddMinutes(16);
        for (var attempt = 0; attempt < 5; attempt++)
            Assert.Null(await verifier.VerifyAsync(account.Id, login.UniqueId, "wrong-password", CancellationToken.None));

        Assert.NotNull(credential.LockedUntil);
        Assert.True(credential.LockedUntil > clock.Now);
        clock.Now = clock.Now.AddMinutes(16);
        Assert.Equal(user.Id, (await verifier.VerifyAsync(account.Id, login.UniqueId, password, CancellationToken.None))!.UserId);
        Assert.Equal(0, credential.FailedAttempts);
        Assert.Null(credential.LockedUntil);

        var oldStamp = credential.SecurityStamp;
        await new LocalSessionRevoker(context).RevokeAsync(login.Id, oldStamp, CancellationToken.None);
        await context.Entry(credential).ReloadAsync();
        Assert.NotEqual(oldStamp, credential.SecurityStamp);

        login.WorkflowState = PseudonymState.Suspended;
        await context.SaveChangesAsync();
        Assert.Null(await verifier.VerifyAsync(account.Id, login.UniqueId, password, CancellationToken.None));
        await transaction.RollbackAsync();
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
