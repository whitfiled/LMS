/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Preferences;
using Contracts.Preferences;
using Contracts.Workflows;
using Xunit;

namespace Application.Tests;

public sealed class NavigationPreferenceWorkflowTests
{
    [Fact]
    public async Task Saves_and_reads_only_the_trusted_users_preference()
    {
        var store = new TestNavigationPreferenceStore();
        using var source = new CancellationTokenSource();
        var user = new TestCurrentUser(42);
        var update = await new UpdateNavigationPreferenceWorkflow(user, store).ExecuteAsync(new(true), source.Token);
        var read = await new GetNavigationPreferenceWorkflow(user, store).ExecuteAsync(source.Token);
        var other = await new GetNavigationPreferenceWorkflow(new TestCurrentUser(43), store).ExecuteAsync(source.Token);

        Assert.True(update.Value!.CollapseGlobalNav);
        Assert.True(read.Value!.CollapseGlobalNav);
        Assert.False(other.Value!.CollapseGlobalNav);
        Assert.Equal(source.Token, store.LastToken);
        Assert.Single(store.Values);
        Assert.True(store.Values[42]);
    }

    [Fact]
    public async Task Anonymous_or_missing_preference_never_writes()
    {
        var store = new TestNavigationPreferenceStore();
        var anonymous = new TestCurrentUser(null);
        var forbidden = await new UpdateNavigationPreferenceWorkflow(anonymous, store).ExecuteAsync(new(true), default);
        var read = await new GetNavigationPreferenceWorkflow(anonymous, store).ExecuteAsync(default);
        var invalid = await new UpdateNavigationPreferenceWorkflow(new TestCurrentUser(42), store).ExecuteAsync(new(null), default);

        Assert.Equal(WorkflowFailureKind.Forbidden, forbidden.FailureKind);
        Assert.Equal(WorkflowFailureKind.Forbidden, read.FailureKind);
        Assert.Equal(WorkflowFailureKind.DomainRejected, invalid.FailureKind);
        Assert.Empty(store.Values);
    }
}

internal sealed class TestNavigationPreferenceStore : IUserNavigationPreferenceStore
{
    public Dictionary<long, bool> Values { get; } = new();
    public CancellationToken LastToken { get; private set; }

    public Task<bool> GetCollapsedAsync(long userId, CancellationToken cancellationToken)
    {
        LastToken = cancellationToken;
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Values.GetValueOrDefault(userId));
    }

    public Task SetCollapsedAsync(long userId, bool collapsed, CancellationToken cancellationToken)
    {
        LastToken = cancellationToken;
        cancellationToken.ThrowIfCancellationRequested();
        Values[userId] = collapsed;
        return Task.CompletedTask;
    }
}
