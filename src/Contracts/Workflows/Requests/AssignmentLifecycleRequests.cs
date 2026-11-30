/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record PublishAssignmentRequest(long AssignmentId);

public sealed record UnpublishAssignmentRequest(long AssignmentId);

public sealed record DeleteAssignmentRequest(long AssignmentId);
