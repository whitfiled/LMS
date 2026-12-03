/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using System.Net.Http.Json;
using Contracts.Accounts;
using WebUI.Services.Accounts;
using Xunit;

namespace Api.Tests;

public sealed class AccountDirectoryClientTests
{
    [Fact]
    public async Task Lists_the_current_users_accounts_and_forwards_the_cursor()
    {
        var handler = new TestHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new AccountDirectoryPage([new AccountSummary(21, "Example")], null))
        });

        var client = new AccountDirectoryClient(new HttpClient(handler) { BaseAddress = new Uri("https://localhost/") });
        var result = await client.ListAsync(20);

        Assert.Equal("/api/accounts?afterId=20", handler.LastUri!.PathAndQuery);
        Assert.Equal("Example", Assert.Single(result.Accounts).Name);
    }

    [Fact]
    public async Task Missing_and_unexpected_account_responses_are_distinct()
    {
        var handler = new TestHandler(request => new HttpResponseMessage(request.RequestUri!.AbsolutePath.EndsWith("/7", StringComparison.Ordinal)
            ? HttpStatusCode.NotFound : HttpStatusCode.InternalServerError));
        var client = new AccountDirectoryClient(new HttpClient(handler) { BaseAddress = new Uri("https://localhost/") });

        Assert.Null(await client.GetAsync(7));
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync(8));
    }

    private sealed class TestHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public Uri? LastUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastUri = request.RequestUri;
            return Task.FromResult(respond(request));
        }
    }
}
