/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Domain.Assignments;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class AssignmentWorkflowRepository(LmsDbContext dbContext) : IAssignmentWorkflowRepository
{
    public async Task<AssignmentWorkflowTarget?> FindForLifecycleAsync(long assignmentId, CancellationToken cancellationToken)
    {
        var assignment = await dbContext.Assignments
            .Include(item => item.Submissions)
            .SingleOrDefaultAsync(item => item.Id == assignmentId, cancellationToken);

        if (assignment is null)
            return null;

        var courseExists = await dbContext.Courses
            .AnyAsync(course => course.Id == assignment.ContextId, cancellationToken);

        return courseExists ? new AssignmentWorkflowTarget(assignment, assignment.ContextId) : null;
    }
}
