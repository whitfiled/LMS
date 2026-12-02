/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Contracts.Authentication;

namespace Application.Authentication;

public sealed class SignInWorkflow(ILocalCredentialVerifier verifier)
{
    public Task<AuthenticatedLogin?> ExecuteAsync(SignInRequest request, CancellationToken cancellationToken)
    {
        if (request.AccountId <= 0 || string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 255 ||
            string.IsNullOrEmpty(request.Password) || request.Password.Length > 1024)
            return Task.FromResult<AuthenticatedLogin?>(null);

        return verifier.VerifyAsync(request.AccountId, request.UserName.Trim(), request.Password, cancellationToken);
    }
}
