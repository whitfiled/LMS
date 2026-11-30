/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record CompleteEnrollmentResponse(long EnrollmentId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record RejectEnrollmentResponse(long EnrollmentId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record DeleteEnrollmentResponse(long EnrollmentId, string WorkflowState, DateTimeOffset UpdatedAt);
