/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Accounts;
using Contracts.Accounts;
using Contracts.Workflows;
using Xunit;

namespace Application.Tests;

public sealed class AssignAccountAdministratorWorkflowTests
{
    [Fact]
    public async Task Success_uses_trusted_actor_clock_and_cancellation()
    {
        var now = new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
        var store = new TestAccountAdministratorStore { Result = new(AssignAdministratorStatus.Success, new(8, 1, 2, 3)) };
        var workflow = new AssignAccountAdministratorWorkflow(new TestCurrentUser(42), store, new FixedTimeProvider(now));
        using var source = new CancellationTokenSource();

        var result = await workflow.ExecuteAsync(1, new(2, 3), source.Token);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, store.ActorId);
        Assert.Equal(now, store.Timestamp);
        Assert.Equal(source.Token, store.Token);
        Assert.Equal(8, result.Value!.Id);
    }

    [Fact]
    public async Task Anonymous_and_invalid_requests_do_not_call_the_store()
    {
        var store = new TestAccountAdministratorStore();
        var anonymous = new AssignAccountAdministratorWorkflow(new TestCurrentUser(null), store, TimeProvider.System);
        var invalid = new AssignAccountAdministratorWorkflow(new TestCurrentUser(42), store, TimeProvider.System);

        Assert.Equal(WorkflowFailureKind.Forbidden, (await anonymous.ExecuteAsync(1, new(2, 3), default)).FailureKind);
        Assert.Equal(WorkflowFailureKind.DomainRejected, (await invalid.ExecuteAsync(1, new(0, 3), default)).FailureKind);
        Assert.Equal(0, store.Calls);
    }

    [Theory]
    [InlineData(AssignAdministratorStatus.Forbidden, WorkflowFailureKind.Forbidden)]
    [InlineData(AssignAdministratorStatus.NotFound, WorkflowFailureKind.NotFound)]
    [InlineData(AssignAdministratorStatus.Rejected, WorkflowFailureKind.DomainRejected)]
    public async Task Store_failures_are_reported_without_parsing_messages(AssignAdministratorStatus status, WorkflowFailureKind expected)
    {
        var store = new TestAccountAdministratorStore { Result = new(status) };
        var workflow = new AssignAccountAdministratorWorkflow(new TestCurrentUser(42), store, TimeProvider.System);

        Assert.Equal(expected, (await workflow.ExecuteAsync(1, new(2, 3), default)).FailureKind);
    }
}

internal sealed class TestAccountAdministratorStore : IAccountAdministratorStore
{
    public AssignAdministratorResult Result { get; set; } = new(AssignAdministratorStatus.Forbidden);
    public int Calls { get; private set; }
    public long ActorId { get; private set; }
    public DateTimeOffset Timestamp { get; private set; }
    public CancellationToken Token { get; private set; }

    public Task<AssignAdministratorResult> AssignAsync(long actorId, long accountId, long userId, long roleId,
        DateTimeOffset timestamp, CancellationToken cancellationToken)
    {
        Calls++;
        ActorId = actorId;
        Timestamp = timestamp;
        Token = cancellationToken;
        return Task.FromResult(Result);
    }
}
