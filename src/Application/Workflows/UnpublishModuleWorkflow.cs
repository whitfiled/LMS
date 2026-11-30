/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class UnpublishModuleWorkflow(
    IModuleWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<UnpublishModuleResponse>> ExecuteAsync(UnpublishModuleRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.ModuleId, "Module");

        if (!validation.IsValid)
            return WorkflowResult<UnpublishModuleResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<UnpublishModuleResponse>.Forbidden("A trusted current user is required.");

        var module = await repository.FindForLifecycleAsync(request.ModuleId, cancellationToken);

        if (module is null)
            return WorkflowResult<UnpublishModuleResponse>.NotFound("Module was not found.");

        if (!await authorization.CanUnpublishModuleAsync(module.ContextId, request.ModuleId, cancellationToken))
            return WorkflowResult<UnpublishModuleResponse>.Forbidden("The current user cannot unpublish this module.");

        if (!module.TryUnpublish(out var error))
            return WorkflowResult<UnpublishModuleResponse>.DomainRejected([error]);

        module.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<UnpublishModuleResponse>.Success(new(request.ModuleId, module.WorkflowState.ToString(), module.UpdatedAt));
    }
}
