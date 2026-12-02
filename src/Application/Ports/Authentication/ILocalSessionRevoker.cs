/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Application.Authentication;

public interface ILocalSessionRevoker
{
    Task RevokeAsync(long pseudonymId, string securityStamp, CancellationToken cancellationToken);
}
