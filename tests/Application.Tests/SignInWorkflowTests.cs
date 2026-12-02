/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Application.Authentication;
using Contracts.Authentication;
using Xunit;

namespace Application.Tests;

internal sealed class TestCredentialVerifier : ILocalCredentialVerifier
{
    public long? AccountId { get; private set; }
    public string? UserName { get; private set; }
    public CancellationToken Token { get; private set; }
    public AuthenticatedLogin? Result { get; set; }

    public Task<AuthenticatedLogin?> VerifyAsync(long accountId, string userName, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        AccountId = accountId;
        UserName = userName;
        Token = cancellationToken;
        return Task.FromResult(Result);
    }
}

public sealed class SignInWorkflowTests
{
    [Fact]
    public async Task Valid_sign_in_passes_account_username_and_cancellation_to_verifier()
    {
        var verifier = new TestCredentialVerifier { Result = new(7, 8, "Jane", "stamp") };
        var workflow = new SignInWorkflow(verifier);
        using var source = new CancellationTokenSource();

        var result = await workflow.ExecuteAsync(new SignInRequest(12, " jane ", "password"), source.Token);

        Assert.Equal(7, result!.UserId);
        Assert.Equal(12, verifier.AccountId);
        Assert.Equal("jane", verifier.UserName);
        Assert.Equal(source.Token, verifier.Token);
    }

    [Theory]
    [InlineData(0, "jane", "password")]
    [InlineData(12, " ", "password")]
    [InlineData(12, "jane", "")]
    public async Task Invalid_request_does_not_query_credentials(long accountId, string userName, string password)
    {
        var verifier = new TestCredentialVerifier();
        var result = await new SignInWorkflow(verifier).ExecuteAsync(new(accountId, userName, password), CancellationToken.None);

        Assert.Null(result);
        Assert.Null(verifier.AccountId);
    }

    [Fact]
    public async Task Cancellation_propagates()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new SignInWorkflow(new TestCredentialVerifier())
            .ExecuteAsync(new(1, "jane", "password"), source.Token));
    }
}
