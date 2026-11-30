/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class RejectEnrollmentWorkflow(
    IEnrollmentWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<RejectEnrollmentResponse>> ExecuteAsync(RejectEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.EnrollmentId, "Enrollment");

        if (!validation.IsValid)
            return WorkflowResult<RejectEnrollmentResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<RejectEnrollmentResponse>.Forbidden("A trusted current user is required.");

        var enrollment = await repository.FindForActivationAsync(request.EnrollmentId, cancellationToken);

        if (enrollment is null)
            return WorkflowResult<RejectEnrollmentResponse>.NotFound("Enrollment was not found.");

        if (!await authorization.CanRejectEnrollmentAsync(enrollment.CourseId, request.EnrollmentId, cancellationToken))
            return WorkflowResult<RejectEnrollmentResponse>.Forbidden("The current user cannot reject this enrollment.");

        if (!enrollment.TryReject(out var error))
            return WorkflowResult<RejectEnrollmentResponse>.DomainRejected([error]);

        enrollment.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<RejectEnrollmentResponse>.Success(new(request.EnrollmentId, enrollment.WorkflowState.ToString(), enrollment.UpdatedAt));
    }
}
