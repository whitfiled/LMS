namespace Contracts.Workflows;

public sealed record PublishCourseRequest(long CourseId);

public sealed record ActivateEnrollmentRequest(long EnrollmentId);

public sealed record PublishCourseResponse(long CourseId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record ActivateEnrollmentResponse(long EnrollmentId, string WorkflowState, DateTimeOffset UpdatedAt);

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

    public static WorkflowResult<T> Success(T value) => new(value, WorkflowFailureKind.None, []);
    public static WorkflowResult<T> NotFound(string message) => new(default, WorkflowFailureKind.NotFound, [message]);
    public static WorkflowResult<T> Forbidden(string message) => new(default, WorkflowFailureKind.Forbidden, [message]);
    public static WorkflowResult<T> DomainRejected(IEnumerable<string> errors) => new(default, WorkflowFailureKind.DomainRejected, errors.ToArray());
}
