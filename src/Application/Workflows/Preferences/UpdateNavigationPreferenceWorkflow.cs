/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Workflows;
using Contracts.Preferences;
using Contracts.Workflows;

namespace Application.Preferences;

public sealed class UpdateNavigationPreferenceWorkflow(ITrustedCurrentUser currentUser, IUserNavigationPreferenceStore store)
{
    public async Task<WorkflowResult<NavigationPreferenceResponse>> ExecuteAsync(UpdateNavigationPreferenceRequest request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId || userId <= 0)
            return WorkflowResult<NavigationPreferenceResponse>.Forbidden("A trusted current user is required.");

        if (request.CollapseGlobalNav is not bool collapsed)
            return WorkflowResult<NavigationPreferenceResponse>.DomainRejected(["The navigation preference is required."]);

        await store.SetCollapsedAsync(userId, collapsed, cancellationToken);
        return WorkflowResult<NavigationPreferenceResponse>.Success(new(collapsed));
    }
}
