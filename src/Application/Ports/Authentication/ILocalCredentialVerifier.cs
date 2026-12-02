/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Application.Authentication;

public sealed record AuthenticatedLogin(long UserId, long PseudonymId, string Name, string SecurityStamp);

public interface ILocalCredentialVerifier
{
    Task<AuthenticatedLogin?> VerifyAsync(long accountId, string userName, string password, CancellationToken cancellationToken);
}
