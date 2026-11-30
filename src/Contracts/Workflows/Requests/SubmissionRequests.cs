/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record GradeSubmissionRequest(long SubmissionId, double? Score, string? Grade, string? Feedback = null);

public sealed record PostGradeRequest(long SubmissionId);
