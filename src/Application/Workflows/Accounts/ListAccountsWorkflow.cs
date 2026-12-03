/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Workflows;
using Contracts.Accounts;
using Contracts.Workflows;

namespace Application.Accounts;

public sealed class ListAccountsWorkflow(ITrustedCurrentUser currentUser, IAccountDirectory directory)
{
    private const int PageSize = 50;

    public async Task<WorkflowResult<AccountDirectoryPage>> ExecuteAsync(long? afterId, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId || userId <= 0)
            return WorkflowResult<AccountDirectoryPage>.Forbidden("A trusted current user is required.");

        if (afterId is <= 0)
            return WorkflowResult<AccountDirectoryPage>.DomainRejected(["The account cursor must be positive."]);

        var accounts = await directory.ListDirectAdminAccountsAsync(userId, afterId ?? 0, PageSize + 1, cancellationToken);
        var page = accounts.Take(PageSize).ToArray();
        var nextAfterId = accounts.Count > PageSize ? page[^1].Id : (long?)null;

        return WorkflowResult<AccountDirectoryPage>.Success(new(page, nextAfterId));
    }
}
