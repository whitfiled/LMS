/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class CompleteEnrollmentWorkflow(
    IEnrollmentWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<CompleteEnrollmentResponse>> ExecuteAsync(CompleteEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.EnrollmentId, "Enrollment");

        if (!validation.IsValid)
            return WorkflowResult<CompleteEnrollmentResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<CompleteEnrollmentResponse>.Forbidden("A trusted current user is required.");

        var enrollment = await repository.FindForActivationAsync(request.EnrollmentId, cancellationToken);

        if (enrollment is null)
            return WorkflowResult<CompleteEnrollmentResponse>.NotFound("Enrollment was not found.");

        if (!await authorization.CanCompleteEnrollmentAsync(enrollment.CourseId, request.EnrollmentId, cancellationToken))
            return WorkflowResult<CompleteEnrollmentResponse>.Forbidden("The current user cannot complete this enrollment.");

        var completedAt = timeProvider.GetUtcNow();

        if (!enrollment.TryComplete(completedAt, out var error))
            return WorkflowResult<CompleteEnrollmentResponse>.DomainRejected([error]);

        enrollment.UpdatedAt = completedAt;
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<CompleteEnrollmentResponse>.Success(new(request.EnrollmentId, enrollment.WorkflowState.ToString(), completedAt));
    }
}
