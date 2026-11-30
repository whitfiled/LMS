/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

namespace Contracts.Workflows;

public sealed record SubmitWorkBody(string? Body, string? Url, string? SubmissionType);

public sealed record GradeSubmissionBody(double? Score, string? Grade, string? Feedback);
