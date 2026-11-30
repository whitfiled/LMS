/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public enum WorkflowFailureKind
{
    None,
    NotFound,
    Forbidden,
    DomainRejected
}

public sealed record WorkflowResult<T>(T? Value, WorkflowFailureKind FailureKind, IReadOnlyList<string> Errors)
{
    public bool IsSuccess => FailureKind == WorkflowFailureKind.None;

    public static WorkflowResult<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new(value, WorkflowFailureKind.None, []);
    }

    public static WorkflowResult<T> NotFound(string message) => new(default, WorkflowFailureKind.NotFound, [message]);

    public static WorkflowResult<T> Forbidden(string message) => new(default, WorkflowFailureKind.Forbidden, [message]);

    public static WorkflowResult<T> DomainRejected(IEnumerable<string> errors) => new(default, WorkflowFailureKind.DomainRejected, errors.ToArray());
}
