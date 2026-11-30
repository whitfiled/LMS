/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;
using Domain.Modules;

namespace Application.Workflows;

public sealed class EvaluateModuleWorkflow(
    IModuleWorkflowRepository repository,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<EvaluateModuleResponse>> ExecuteAsync(EvaluateModuleRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.ModuleId, "Module");

        if (!validation.IsValid)
            return WorkflowResult<EvaluateModuleResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<EvaluateModuleResponse>.Forbidden("A trusted current user is required.");

        var module = await repository.FindForLifecycleAsync(request.ModuleId, cancellationToken);

        if (module is null)
            return WorkflowResult<EvaluateModuleResponse>.NotFound("Module was not found.");

        if (!await authorization.CanEvaluateModuleAsync(module.ContextId, request.ModuleId, cancellationToken))
            return WorkflowResult<EvaluateModuleResponse>.Forbidden("The current user cannot evaluate this module.");

        var result = ModuleBehavior.Evaluate(
            module,
            request.Prerequisites.Select(item => new ModulePrerequisiteEvidence(item.PrerequisiteModuleId, item.Completed)),
            request.Items.Select(item => new ModuleItemEvidence(item.ItemId, item.Completed, item.Score, item.Percentage)),
            timeProvider.GetUtcNow());

        return WorkflowResult<EvaluateModuleResponse>.Success(new(
            request.ModuleId,
            result.IsUnlocked,
            result.IsComplete,
            result.LockedItemIds,
            result.AccessibleItemIds,
            result.Errors));
    }
}
