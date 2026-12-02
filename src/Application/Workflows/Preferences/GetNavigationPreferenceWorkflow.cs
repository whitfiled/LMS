/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Workflows;
using Contracts.Preferences;
using Contracts.Workflows;

namespace Application.Preferences;

public sealed class GetNavigationPreferenceWorkflow(ITrustedCurrentUser currentUser, IUserNavigationPreferenceStore store)
{
    public async Task<WorkflowResult<NavigationPreferenceResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId || userId <= 0)
            return WorkflowResult<NavigationPreferenceResponse>.Forbidden("A trusted current user is required.");

        var collapsed = await store.GetCollapsedAsync(userId, cancellationToken);
        return WorkflowResult<NavigationPreferenceResponse>.Success(new(collapsed));
    }
}
