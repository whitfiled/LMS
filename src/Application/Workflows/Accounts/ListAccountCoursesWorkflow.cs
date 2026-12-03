/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Workflows;
using Contracts.Accounts;
using Contracts.Workflows;

namespace Application.Accounts;

public sealed class ListAccountCoursesWorkflow(ITrustedCurrentUser currentUser, IAccountCourseReader reader)
{
    private const int PageSize = 50;

    public async Task<WorkflowResult<AccountCoursePage>> ExecuteAsync(long accountId, long? afterId, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId || userId <= 0)
            return WorkflowResult<AccountCoursePage>.Forbidden("A trusted current user is required.");

        if (accountId <= 0)
            return WorkflowResult<AccountCoursePage>.NotFound("Account was not found.");

        if (afterId is <= 0)
            return WorkflowResult<AccountCoursePage>.DomainRejected(["The course cursor must be positive."]);

        var result = await reader.ListAsync(userId, accountId, afterId ?? 0, PageSize + 1, cancellationToken);

        if (result.Status == AccountCourseReadStatus.NotFound)
            return WorkflowResult<AccountCoursePage>.NotFound("Account was not found.");

        if (result.Status == AccountCourseReadStatus.Forbidden)
            return WorkflowResult<AccountCoursePage>.Forbidden("You cannot view courses in this account.");

        if (result.Status != AccountCourseReadStatus.Success || result.Courses is null)
            throw new InvalidOperationException("The account course reader returned an invalid result.");

        var courses = result.Courses.Take(PageSize).ToArray();
        var nextAfterId = result.Courses.Count > PageSize ? courses[^1].Id : (long?)null;
        return WorkflowResult<AccountCoursePage>.Success(new(courses, nextAfterId));
    }
}
