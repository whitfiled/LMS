/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Xunit;

namespace Contracts.Tests;

public sealed class WorkflowRequestValidatorTests
{
    [Fact]
    public void PositiveIdentifierAcceptsAStoredIdentifier()
    {
        var result = WorkflowRequestValidator.PositiveIdentifier(12, "Course");

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void PositiveIdentifierRejectsMissingOrNegativeIdentifiers(long value)
    {
        var result = WorkflowRequestValidator.PositiveIdentifier(value, "Course");

        Assert.False(result.IsValid);
        Assert.Equal(["Course id is required."], result.Errors);
    }
}
