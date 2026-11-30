/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class UnpublishAssignmentWorkflow(
    IAssignmentWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<UnpublishAssignmentResponse>> ExecuteAsync(UnpublishAssignmentRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.AssignmentId, "Assignment");

        if (!validation.IsValid)
            return WorkflowResult<UnpublishAssignmentResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<UnpublishAssignmentResponse>.Forbidden("A trusted current user is required.");

        var target = await repository.FindForLifecycleAsync(request.AssignmentId, cancellationToken);

        if (target is null)
            return WorkflowResult<UnpublishAssignmentResponse>.NotFound("Assignment was not found.");

        if (!await authorization.CanUnpublishAssignmentAsync(target.CourseId, request.AssignmentId, cancellationToken))
            return WorkflowResult<UnpublishAssignmentResponse>.Forbidden("The current user cannot unpublish this assignment.");

        if (!target.Assignment.TryUnpublish(out var error))
            return WorkflowResult<UnpublishAssignmentResponse>.DomainRejected([error]);

        target.Assignment.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<UnpublishAssignmentResponse>.Success(new(request.AssignmentId, target.Assignment.WorkflowState.ToString(), target.Assignment.UpdatedAt!.Value));
    }
}
