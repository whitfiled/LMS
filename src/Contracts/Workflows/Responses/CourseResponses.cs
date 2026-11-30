/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record PublishCourseResponse(long CourseId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record ActivateEnrollmentResponse(long EnrollmentId, string WorkflowState, DateTimeOffset UpdatedAt);
