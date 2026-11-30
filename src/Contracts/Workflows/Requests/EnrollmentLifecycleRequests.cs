/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record CompleteEnrollmentRequest(long EnrollmentId);

public sealed record RejectEnrollmentRequest(long EnrollmentId);

public sealed record DeleteEnrollmentRequest(long EnrollmentId);
