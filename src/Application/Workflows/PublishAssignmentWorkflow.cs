/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;
using Domain.Grading;

namespace Application.Workflows;

public sealed class PublishAssignmentWorkflow(
    IAssignmentWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<PublishAssignmentResponse>> ExecuteAsync(PublishAssignmentRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.AssignmentId, "Assignment");

        if (!validation.IsValid)
            return WorkflowResult<PublishAssignmentResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<PublishAssignmentResponse>.Forbidden("A trusted current user is required.");

        var target = await repository.FindForLifecycleAsync(request.AssignmentId, cancellationToken);

        if (target is null)
            return WorkflowResult<PublishAssignmentResponse>.NotFound("Assignment was not found.");

        if (!await authorization.CanPublishAssignmentAsync(target.CourseId, request.AssignmentId, cancellationToken))
            return WorkflowResult<PublishAssignmentResponse>.Forbidden("The current user cannot publish this assignment.");

        if (!target.Assignment.TryPublish(out var error))
            return WorkflowResult<PublishAssignmentResponse>.DomainRejected([error]);

        target.Assignment.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<PublishAssignmentResponse>.Success(new(request.AssignmentId, target.Assignment.WorkflowState.ToString(), target.Assignment.UpdatedAt!.Value));
    }
}
