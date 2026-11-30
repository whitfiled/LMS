/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record SubmitAssignmentWorkRequest(long AssignmentId, string? Body = null, string? Url = null, string? SubmissionType = null);
