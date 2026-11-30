/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Domain.Courses;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class CourseWorkflowRepository(LmsDbContext dbContext) : ICourseWorkflowRepository
{
    public Task<Course?> FindForPublishingAsync(long courseId, CancellationToken cancellationToken) =>
        dbContext.Courses
            .Include(course => course.Account)
            .Include(course => course.RootAccount)
            .Include(course => course.EnrollmentTerm)
            .Include(course => course.Enrollments)
            .SingleOrDefaultAsync(course => course.Id == courseId, cancellationToken);
}
