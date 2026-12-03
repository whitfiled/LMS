/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Workflows;
using Contracts.Accounts;
using Contracts.Workflows;

namespace Application.Accounts;

public sealed class AssignAccountAdministratorWorkflow(ITrustedCurrentUser currentUser, IAccountAdministratorStore store, TimeProvider clock)
{
    public async Task<WorkflowResult<AccountAdministratorResponse>> ExecuteAsync(long accountId,
        AssignAccountAdministratorRequest request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long actorId || actorId <= 0)
            return WorkflowResult<AccountAdministratorResponse>.Forbidden("A trusted current user is required.");

        if (accountId <= 0 || request.UserId <= 0 || request.RoleId <= 0)
            return WorkflowResult<AccountAdministratorResponse>.DomainRejected(["Account, user, and role IDs must be positive."]);

        var result = await store.AssignAsync(actorId, accountId, request.UserId, request.RoleId, clock.GetUtcNow(), cancellationToken);

        return result.Status switch
        {
            AssignAdministratorStatus.Success when result.Administrator is not null => WorkflowResult<AccountAdministratorResponse>.Success(result.Administrator),
            AssignAdministratorStatus.Forbidden => WorkflowResult<AccountAdministratorResponse>.Forbidden("You cannot assign this administrator role."),
            AssignAdministratorStatus.NotFound => WorkflowResult<AccountAdministratorResponse>.NotFound("The account, user, or role was not found."),
            AssignAdministratorStatus.Rejected => WorkflowResult<AccountAdministratorResponse>.DomainRejected(["The administrator membership could not be assigned."]),
            _ => throw new InvalidOperationException("The administrator store returned an invalid result.")
        };
    }
}
