/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Domain.Enrollments;

namespace Application.Workflows;

public interface IEnrollmentWorkflowRepository
{
    Task<Enrollment?> FindForActivationAsync(long enrollmentId, CancellationToken cancellationToken);
}
