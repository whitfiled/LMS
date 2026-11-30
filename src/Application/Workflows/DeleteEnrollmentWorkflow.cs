/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class DeleteEnrollmentWorkflow(
    IEnrollmentWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<DeleteEnrollmentResponse>> ExecuteAsync(DeleteEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.EnrollmentId, "Enrollment");

        if (!validation.IsValid)
            return WorkflowResult<DeleteEnrollmentResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<DeleteEnrollmentResponse>.Forbidden("A trusted current user is required.");

        var enrollment = await repository.FindForActivationAsync(request.EnrollmentId, cancellationToken);

        if (enrollment is null)
            return WorkflowResult<DeleteEnrollmentResponse>.NotFound("Enrollment was not found.");

        if (!await authorization.CanDeleteEnrollmentAsync(enrollment.CourseId, request.EnrollmentId, cancellationToken))
            return WorkflowResult<DeleteEnrollmentResponse>.Forbidden("The current user cannot delete this enrollment.");

        if (!enrollment.TryDelete(out var error))
            return WorkflowResult<DeleteEnrollmentResponse>.DomainRejected([error]);

        enrollment.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<DeleteEnrollmentResponse>.Success(new(request.EnrollmentId, enrollment.WorkflowState.ToString(), enrollment.UpdatedAt));
    }
}
