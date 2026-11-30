/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 *
 * This software and its associated source code, documentation, and other
 * materials are private and proprietary property of the copyright holder.
 * No permission or license is granted to use, copy, modify, publish,
 * distribute, sublicense, sell, or create derivative works without prior
 * written permission.
 */

using Contracts.Workflows;
using Contracts.Validation;

namespace Application.Workflows;

public sealed class ActivateEnrollmentWorkflow(
    IEnrollmentWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<ActivateEnrollmentResponse>> ExecuteAsync(ActivateEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var requestValidation = WorkflowRequestValidator.PositiveIdentifier(request.EnrollmentId, "Enrollment");

        if (!requestValidation.IsValid)
            return WorkflowResult<ActivateEnrollmentResponse>.DomainRejected(requestValidation.Errors);

        var enrollment = await repository.FindForActivationAsync(request.EnrollmentId, cancellationToken);

        if (enrollment is null)
            return WorkflowResult<ActivateEnrollmentResponse>.NotFound("Enrollment was not found.");

        if (currentUser.UserId is null || !await authorization.CanActivateEnrollmentAsync(enrollment.CourseId, request.EnrollmentId, cancellationToken))
            return WorkflowResult<ActivateEnrollmentResponse>.Forbidden("The current user cannot activate this enrollment.");

        if (enrollment.Course is null || enrollment.CourseSection is null || enrollment.Role is null)
            return WorkflowResult<ActivateEnrollmentResponse>.DomainRejected(["Enrollment course, course section, and role are required."]);

        if (!enrollment.TryActivate(out var error))
            return WorkflowResult<ActivateEnrollmentResponse>.DomainRejected([error]);

        enrollment.UpdatedAt = timeProvider.GetUtcNow();

        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<ActivateEnrollmentResponse>.Success(new ActivateEnrollmentResponse(request.EnrollmentId, enrollment.WorkflowState.ToString(), enrollment.UpdatedAt));
    }
}
