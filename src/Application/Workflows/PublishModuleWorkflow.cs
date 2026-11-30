/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class PublishModuleWorkflow(
    IModuleWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<PublishModuleResponse>> ExecuteAsync(PublishModuleRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.ModuleId, "Module");

        if (!validation.IsValid)
            return WorkflowResult<PublishModuleResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<PublishModuleResponse>.Forbidden("A trusted current user is required.");

        var module = await repository.FindForLifecycleAsync(request.ModuleId, cancellationToken);

        if (module is null)
            return WorkflowResult<PublishModuleResponse>.NotFound("Module was not found.");

        if (!await authorization.CanPublishModuleAsync(module.ContextId, request.ModuleId, cancellationToken))
            return WorkflowResult<PublishModuleResponse>.Forbidden("The current user cannot publish this module.");

        if (!module.TryPublish(out var error))
            return WorkflowResult<PublishModuleResponse>.DomainRejected([error]);

        module.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<PublishModuleResponse>.Success(new(request.ModuleId, module.WorkflowState.ToString(), module.UpdatedAt));
    }
}
