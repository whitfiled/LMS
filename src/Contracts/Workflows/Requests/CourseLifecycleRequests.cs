/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record CompleteCourseRequest(long CourseId);

public sealed record ReopenCourseRequest(long CourseId);

public sealed record DeleteCourseRequest(long CourseId);
