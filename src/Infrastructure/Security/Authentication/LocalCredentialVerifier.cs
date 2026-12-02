/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Application.Authentication;
using Domain.Accounts;
using Domain.Authentication;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Security.Authentication;

public sealed class LocalCredentialVerifier(LmsDbContext dbContext, IPasswordHasher<LocalCredential> hasher, TimeProvider clock) : ILocalCredentialVerifier
{
    private static readonly LocalCredential DummyCredential = new();
    private static readonly string DummyHash = new PasswordHasher<LocalCredential>().HashPassword(DummyCredential, Guid.NewGuid().ToString("N"));

    public async Task<AuthenticatedLogin?> VerifyAsync(long accountId, string userName, string password, CancellationToken cancellationToken)
    {
        var currentTransaction = dbContext.Database.CurrentTransaction;

        if (currentTransaction is not null && currentTransaction.GetDbTransaction().IsolationLevel != IsolationLevel.Serializable)
            throw new InvalidOperationException("Credential verification requires a serializable transaction.");

        await using var transaction = currentTransaction is null
            ? await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
            : null;

        var credential = await dbContext.LocalCredentials
            .Include(item => item.Pseudonym).ThenInclude(login => login.User)
            .Include(item => item.Pseudonym).ThenInclude(login => login.Account)
            .SingleOrDefaultAsync(item => item.Pseudonym.AccountId == accountId && item.Pseudonym.UniqueId == userName, cancellationToken);

        if (credential is null)
        {
            hasher.VerifyHashedPassword(DummyCredential, DummyHash, password);
            return null;
        }

        var now = clock.GetUtcNow();
        var verified = hasher.VerifyHashedPassword(credential, credential.PasswordHash, password);
        var login = credential.Pseudonym;

        if (credential.LockedUntil > now || login.WorkflowState != PseudonymState.Active ||
            login.Account.WorkflowState != AccountState.Active || login.User.WorkflowState != UserState.Registered)
            return null;

        if (verified == PasswordVerificationResult.Failed)
        {
            if (credential.LockedUntil is not null && credential.LockedUntil <= now)
            {
                credential.FailedAttempts = 0;
                credential.LockedUntil = null;
            }

            credential.FailedAttempts++;

            if (credential.FailedAttempts >= 5)
                credential.LockedUntil = now.AddMinutes(15);

            await dbContext.SaveChangesAsync(cancellationToken);
            if (transaction is not null)
                await transaction.CommitAsync(cancellationToken);
            return null;
        }

        credential.FailedAttempts = 0;
        credential.LockedUntil = null;

        if (verified == PasswordVerificationResult.SuccessRehashNeeded)
            credential.PasswordHash = hasher.HashPassword(credential, password);

        await dbContext.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);

        return new AuthenticatedLogin(login.UserId, login.Id, login.User.Name, credential.SecurityStamp);
    }
}
