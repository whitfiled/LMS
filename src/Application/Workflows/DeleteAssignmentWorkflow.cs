/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class DeleteAssignmentWorkflow(
    IAssignmentWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<DeleteAssignmentResponse>> ExecuteAsync(DeleteAssignmentRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.AssignmentId, "Assignment");

        if (!validation.IsValid)
            return WorkflowResult<DeleteAssignmentResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<DeleteAssignmentResponse>.Forbidden("A trusted current user is required.");

        var target = await repository.FindForLifecycleAsync(request.AssignmentId, cancellationToken);

        if (target is null)
            return WorkflowResult<DeleteAssignmentResponse>.NotFound("Assignment was not found.");

        if (!await authorization.CanDeleteAssignmentAsync(target.CourseId, request.AssignmentId, cancellationToken))
            return WorkflowResult<DeleteAssignmentResponse>.Forbidden("The current user cannot delete this assignment.");

        if (!target.Assignment.TryDelete(out var error))
            return WorkflowResult<DeleteAssignmentResponse>.DomainRejected([error]);

        target.Assignment.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<DeleteAssignmentResponse>.Success(new(request.AssignmentId, target.Assignment.WorkflowState.ToString(), target.Assignment.UpdatedAt!.Value));
    }
}
