/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Application.Accounts;
using Contracts.Accounts;
using Domain.Courses;
using Domain.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories.Accounts;

public sealed class AccountCourseReader(LmsDbContext dbContext, IAccountDirectory directory, IAccountPermissionReader permissions) : IAccountCourseReader
{
    public async Task<AccountCourseReadResult> ListAsync(long userId, long accountId, long afterId, int limit, CancellationToken cancellationToken)
    {
        var currentTransaction = dbContext.Database.CurrentTransaction;

        if (currentTransaction is not null && currentTransaction.GetDbTransaction().IsolationLevel != IsolationLevel.Serializable)
            throw new InvalidOperationException("Reading account courses requires a serializable transaction.");

        await using var transaction = currentTransaction is null
            ? await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
            : null;

        if (await directory.FindDirectAdminAccountAsync(userId, accountId, cancellationToken) is null)
            return new(AccountCourseReadStatus.NotFound);

        if (!await permissions.IsAllowedAsync(userId, accountId, AccountPermissions.ReadCourseList, null, cancellationToken))
            return new(AccountCourseReadStatus.Forbidden);

        var rootAccountId = await dbContext.Accounts.AsNoTracking()
            .Where(account => account.Id == accountId)
            .Select(account => account.RootAccountId ?? account.Id)
            .SingleAsync(cancellationToken);

        var courses = await dbContext.Courses.AsNoTracking()
            .Where(course => course.AccountId == accountId && (course.RootAccountId == 0 || course.RootAccountId == rootAccountId) &&
                             course.Id > afterId && course.WorkflowState != CourseState.Deleted)
            .OrderBy(course => course.Id)
            .Take(limit)
            .Select(course => new AccountCourseSummary(course.Id, course.Name, course.CourseCode))
            .ToListAsync(cancellationToken);

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);

        return new(AccountCourseReadStatus.Success, courses);
    }
}
