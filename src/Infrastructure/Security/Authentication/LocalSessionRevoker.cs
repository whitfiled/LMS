/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Authentication;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Security.Authentication;

public sealed class LocalSessionRevoker(LmsDbContext dbContext) : ILocalSessionRevoker
{
    public async Task RevokeAsync(long pseudonymId, string securityStamp, CancellationToken cancellationToken)
    {
        var replacementStamp = Guid.NewGuid().ToString("N");
        await dbContext.LocalCredentials
            .Where(item => item.PseudonymId == pseudonymId && item.SecurityStamp == securityStamp)
            .ExecuteUpdateAsync(update => update.SetProperty(item => item.SecurityStamp, replacementStamp), cancellationToken);
    }
}
