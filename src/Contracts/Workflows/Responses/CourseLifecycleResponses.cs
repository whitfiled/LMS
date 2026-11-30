/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record CompleteCourseResponse(long CourseId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record ReopenCourseResponse(long CourseId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record DeleteCourseResponse(long CourseId, string WorkflowState, DateTimeOffset UpdatedAt);
