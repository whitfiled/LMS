/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record SubmitAssignmentWorkResponse(long AssignmentId, long StudentId, int Attempt, DateTimeOffset UpdatedAt);

public sealed record GradeSubmissionResponse(long SubmissionId, DateTimeOffset GradedAt);

public sealed record PostGradeResponse(long SubmissionId, DateTimeOffset PostedAt);
