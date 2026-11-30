/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Domain.Assignments;

namespace Application.Workflows;

public sealed record AssignmentWorkflowTarget(Assignment Assignment, long CourseId);

public interface IAssignmentWorkflowRepository
{
    Task<AssignmentWorkflowTarget?> FindForLifecycleAsync(long assignmentId, CancellationToken cancellationToken);
}
