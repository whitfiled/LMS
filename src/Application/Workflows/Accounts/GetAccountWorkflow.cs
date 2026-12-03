/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Workflows;
using Contracts.Accounts;
using Contracts.Workflows;

namespace Application.Accounts;

public sealed class GetAccountWorkflow(ITrustedCurrentUser currentUser, IAccountDirectory directory)
{
    public async Task<WorkflowResult<AccountSummary>> ExecuteAsync(long accountId, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId || userId <= 0)
            return WorkflowResult<AccountSummary>.Forbidden("A trusted current user is required.");

        if (accountId <= 0)
            return WorkflowResult<AccountSummary>.NotFound("Account was not found.");

        var account = await directory.FindDirectAdminAccountAsync(userId, accountId, cancellationToken);

        return account is null
            ? WorkflowResult<AccountSummary>.NotFound("Account was not found.")
            : WorkflowResult<AccountSummary>.Success(account);
    }
}
