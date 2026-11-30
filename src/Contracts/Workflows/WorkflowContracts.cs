/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 *
 * This software and its associated source code, documentation, and other
 * materials are private and proprietary property of the copyright holder.
 * No permission or license is granted to use, copy, modify, publish,
 * distribute, sublicense, sell, or create derivative works without prior
 * written permission.
 */

namespace Contracts.Workflows;

public sealed record PublishCourseRequest(long CourseId);

public sealed record ActivateEnrollmentRequest(long EnrollmentId);

public sealed record SubmitAssignmentWorkRequest(
    long AssignmentId,
    string? Body = null,
    string? Url = null,
    string? SubmissionType = null);

public sealed record GradeSubmissionRequest(
    long SubmissionId,
    double? Score,
    string? Grade,
    string? Feedback = null);

public sealed record PostGradeRequest(long SubmissionId);

public sealed record GetMyPublishedGradeRequest(long AssignmentId);

public sealed record PublishCourseResponse(long CourseId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record ActivateEnrollmentResponse(long EnrollmentId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record SubmitAssignmentWorkResponse(long AssignmentId, long StudentId, int Attempt, DateTimeOffset UpdatedAt);

public sealed record GradeSubmissionResponse(long SubmissionId, DateTimeOffset GradedAt);

public sealed record PostGradeResponse(long SubmissionId, DateTimeOffset PostedAt);

public sealed record MyPublishedGradeResponse(string? Grade, double? Score, string? Feedback, bool IsPublished);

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

    public static WorkflowResult<T> DomainRejected(IEnumerable<string> errors) =>
        new(default, WorkflowFailureKind.DomainRejected, errors.ToArray());
}
