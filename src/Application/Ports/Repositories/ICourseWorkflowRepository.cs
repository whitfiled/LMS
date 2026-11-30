/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Domain.Courses;

namespace Application.Workflows;

public interface ICourseWorkflowRepository
{
    Task<Course?> FindForPublishingAsync(long courseId, CancellationToken cancellationToken);
}
