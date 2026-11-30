/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Domain.Enrollments;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class EnrollmentWorkflowRepository(LmsDbContext dbContext) : IEnrollmentWorkflowRepository
{
    public Task<Enrollment?> FindForActivationAsync(long enrollmentId, CancellationToken cancellationToken) =>
        dbContext.Set<Enrollment>()
            .Include(enrollment => enrollment.Course)
            .Include(enrollment => enrollment.CourseSection)
            .Include(enrollment => enrollment.Role)
            .SingleOrDefaultAsync(enrollment => enrollment.Id == enrollmentId, cancellationToken);
}
