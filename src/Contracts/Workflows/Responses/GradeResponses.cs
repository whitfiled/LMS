/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record MyPublishedGradeResponse(string? Grade, double? Score, string? Feedback, bool IsPublished);
