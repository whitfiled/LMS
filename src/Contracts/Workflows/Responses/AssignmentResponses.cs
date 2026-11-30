/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record PublishAssignmentResponse(long AssignmentId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record UnpublishAssignmentResponse(long AssignmentId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record DeleteAssignmentResponse(long AssignmentId, string WorkflowState, DateTimeOffset UpdatedAt);
