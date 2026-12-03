/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Contracts.Accounts;

namespace Application.Accounts;

public enum AccountCourseReadStatus
{
    Success,
    NotFound,
    Forbidden
}

public sealed record AccountCourseReadResult(AccountCourseReadStatus Status, IReadOnlyList<AccountCourseSummary>? Courses = null);

public interface IAccountCourseReader
{
    Task<AccountCourseReadResult> ListAsync(long userId, long accountId, long afterId, int limit, CancellationToken cancellationToken);
}
