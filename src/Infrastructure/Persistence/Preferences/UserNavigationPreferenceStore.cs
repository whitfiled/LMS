/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Application.Preferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Preferences;

public sealed class UserNavigationPreferenceStore(LmsDbContext dbContext) : IUserNavigationPreferenceStore
{
    public async Task<bool> GetCollapsedAsync(long userId, CancellationToken cancellationToken) =>
        await dbContext.Set<UserNavigationPreference>().AsNoTracking()
            .Where(preference => preference.UserId == userId)
            .Select(preference => preference.CollapseGlobalNav)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task SetCollapsedAsync(long userId, bool collapsed, CancellationToken cancellationToken)
    {
        var currentTransaction = dbContext.Database.CurrentTransaction;

        if (currentTransaction is not null && currentTransaction.GetDbTransaction().IsolationLevel != IsolationLevel.Serializable)
            throw new InvalidOperationException("Updating preferences requires a serializable transaction.");

        await using var transaction = currentTransaction is null
            ? await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
            : null;

        await dbContext.Database.ExecuteSqlAsync($"""
            UPDATE [UserNavigationPreferences] WITH (UPDLOCK, HOLDLOCK)
            SET [CollapseGlobalNav] = {collapsed}
            WHERE [UserId] = {userId};
            IF @@ROWCOUNT = 0
                INSERT INTO [UserNavigationPreferences] ([UserId], [CollapseGlobalNav]) VALUES ({userId}, {collapsed});
            """, cancellationToken);

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
    }
}
