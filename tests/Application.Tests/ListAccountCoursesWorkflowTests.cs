/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Accounts;
using Contracts.Accounts;
using Contracts.Workflows;
using Xunit;

namespace Application.Tests;

public sealed class ListAccountCoursesWorkflowTests
{
    [Fact]
    public async Task Returns_a_page_using_the_trusted_user_and_cancellation_token()
    {
        var reader = new TestAccountCourseReader
        {
            Result = new(AccountCourseReadStatus.Success,
                Enumerable.Range(1, 51).Select(id => new AccountCourseSummary(id, $"Course {id}", $"C{id}")).ToArray())
        };

        using var cancellation = new CancellationTokenSource();
        var result = await new ListAccountCoursesWorkflow(new TestCurrentUser(42), reader).ExecuteAsync(7, null, cancellation.Token);

        Assert.Equal(42, reader.UserId);
        Assert.Equal(7, reader.AccountId);
        Assert.Equal(cancellation.Token, reader.Token);
        Assert.Equal(50, result.Value!.Courses.Count);
        Assert.Equal(50, result.Value.NextAfterId);
    }

    [Theory]
    [InlineData(AccountCourseReadStatus.NotFound, WorkflowFailureKind.NotFound)]
    [InlineData(AccountCourseReadStatus.Forbidden, WorkflowFailureKind.Forbidden)]
    public async Task Does_not_return_courses_when_access_fails(AccountCourseReadStatus status, WorkflowFailureKind expected)
    {
        var reader = new TestAccountCourseReader { Result = new(status) };
        var result = await new ListAccountCoursesWorkflow(new TestCurrentUser(42), reader).ExecuteAsync(7, null, default);

        Assert.Equal(expected, result.FailureKind);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task Rejects_anonymous_and_invalid_requests_before_reading()
    {
        var reader = new TestAccountCourseReader();
        var anonymous = await new ListAccountCoursesWorkflow(new TestCurrentUser(null), reader).ExecuteAsync(7, null, default);
        var invalid = await new ListAccountCoursesWorkflow(new TestCurrentUser(42), reader).ExecuteAsync(7, 0, default);

        Assert.Equal(WorkflowFailureKind.Forbidden, anonymous.FailureKind);
        Assert.Equal(WorkflowFailureKind.DomainRejected, invalid.FailureKind);
        Assert.Equal(0, reader.Calls);
    }
}

internal sealed class TestAccountCourseReader : IAccountCourseReader
{
    public AccountCourseReadResult Result { get; set; } = new(AccountCourseReadStatus.Success, []);
    public long UserId { get; private set; }
    public long AccountId { get; private set; }
    public CancellationToken Token { get; private set; }
    public int Calls { get; private set; }

    public Task<AccountCourseReadResult> ListAsync(long userId, long accountId, long afterId, int limit, CancellationToken cancellationToken)
    {
        Calls++;
        UserId = userId;
        AccountId = accountId;
        Token = cancellationToken;
        return Task.FromResult(Result);
    }
}
