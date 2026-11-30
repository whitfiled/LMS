/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record PublishCourseRequest(long CourseId);

public sealed record ActivateEnrollmentRequest(long EnrollmentId);
