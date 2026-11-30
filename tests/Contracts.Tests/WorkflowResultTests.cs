/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Workflows;
using Xunit;

namespace Contracts.Tests;

public sealed class WorkflowResultTests
{
    [Fact]
    public void SuccessContainsTheResponseAndNoErrors()
    {
        var result = WorkflowResult<string>.Success("accepted");

        Assert.True(result.IsSuccess);
        Assert.Equal("accepted", result.Value);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void SuccessRejectsANullResponse()
    {
        Assert.Throws<ArgumentNullException>(() => WorkflowResult<string>.Success(null!));
    }

    [Theory]
    [InlineData(WorkflowFailureKind.NotFound)]
    [InlineData(WorkflowFailureKind.Forbidden)]
    [InlineData(WorkflowFailureKind.DomainRejected)]
    public void FailureResultsExposeTheirKindAndMessage(WorkflowFailureKind failureKind)
    {
        var result = failureKind switch
        {
            WorkflowFailureKind.NotFound => WorkflowResult<string>.NotFound("missing"),
            WorkflowFailureKind.Forbidden => WorkflowResult<string>.Forbidden("denied"),
            _ => WorkflowResult<string>.DomainRejected(["invalid"])
        };

        Assert.False(result.IsSuccess);
        Assert.Equal(failureKind, result.FailureKind);
        Assert.Single(result.Errors);
        Assert.Null(result.Value);
    }

    [Fact]
    public void DomainRejectedPreservesAllMessagesInOrder()
    {
        var result = WorkflowResult<string>.DomainRejected(["first", "second"]);

        Assert.Equal(["first", "second"], result.Errors);
    }
}
