/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Accounts;
using Contracts.Accounts;
using Contracts.Workflows;
using Xunit;

namespace Application.Tests;

public sealed class AccountDirectoryWorkflowTests
{
    [Fact]
    public async Task List_uses_trusted_identity_and_returns_a_bounded_cursor()
    {
        var directory = new TestAccountDirectory
        {
            Accounts = Enumerable.Range(1, 51).Select(id => new AccountSummary(id, $"Account {id}")).ToArray()
        };

        using var cancellation = new CancellationTokenSource();
        var result = await new ListAccountsWorkflow(new TestCurrentUser(42), directory).ExecuteAsync(null, cancellation.Token);

        Assert.Equal(42, directory.UserId);
        Assert.Equal(51, directory.Limit);
        Assert.Equal(cancellation.Token, directory.Token);
        Assert.Equal(50, result.Value!.Accounts.Count);
        Assert.Equal(50, result.Value.NextAfterId);
    }

    [Fact]
    public async Task Missing_identity_or_invalid_cursor_does_not_query_the_directory()
    {
        var directory = new TestAccountDirectory();
        var anonymous = await new ListAccountsWorkflow(new TestCurrentUser(null), directory).ExecuteAsync(null, default);
        var invalid = await new ListAccountsWorkflow(new TestCurrentUser(42), directory).ExecuteAsync(0, default);

        Assert.Equal(WorkflowFailureKind.Forbidden, anonymous.FailureKind);
        Assert.Equal(WorkflowFailureKind.DomainRejected, invalid.FailureKind);
        Assert.Equal(0, directory.Calls);
    }

    [Fact]
    public async Task Unavailable_account_returns_not_found_without_exposing_its_existence()
    {
        var directory = new TestAccountDirectory();
        var result = await new GetAccountWorkflow(new TestCurrentUser(42), directory).ExecuteAsync(99, default);

        Assert.Equal(42, directory.UserId);
        Assert.Equal(99, directory.AccountId);
        Assert.Equal(WorkflowFailureKind.NotFound, result.FailureKind);
    }
}

internal sealed class TestAccountDirectory : IAccountDirectory
{
    public IReadOnlyList<AccountSummary> Accounts { get; set; } = [];
    public long UserId { get; private set; }
    public long AccountId { get; private set; }
    public int Limit { get; private set; }
    public int Calls { get; private set; }
    public CancellationToken Token { get; private set; }

    public Task<IReadOnlyList<AccountSummary>> ListDirectAdminAccountsAsync(long userId, long afterId, int limit, CancellationToken cancellationToken)
    {
        Calls++;
        UserId = userId;
        Limit = limit;
        Token = cancellationToken;
        return Task.FromResult(Accounts);
    }

    public Task<AccountSummary?> FindDirectAdminAccountAsync(long userId, long accountId, CancellationToken cancellationToken)
    {
        Calls++;
        UserId = userId;
        AccountId = accountId;
        Token = cancellationToken;
        return Task.FromResult(Accounts.SingleOrDefault(account => account.Id == accountId));
    }
}
