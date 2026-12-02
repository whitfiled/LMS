/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using System.Net.Http.Json;
using Contracts.Authentication;
using WebUI.Services.Authentication;
using Xunit;

namespace Api.Tests;

public sealed class SessionClientTests
{
    [Theory]
    [InlineData("text/html", "<html>Fallback page</html>")]
    [InlineData("application/json", "not-json")]
    [InlineData("application/json", "null")]
    [InlineData("application/json", "{\"requestToken\":\"\"}")]
    public async Task Invalid_token_response_is_reported_without_posting_credentials(string mediaType, string body)
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, mediaType)
        });
        var client = new SessionClient(new HttpClient(handler) { BaseAddress = new Uri("https://localhost:7138/") });

        await Assert.ThrowsAsync<HttpRequestException>(() => client.SignInAsync(new SignInRequest(1, "student", "password")));

        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/api/session/antiforgery", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Valid_token_is_sent_to_login_endpoint()
    {
        var handler = new RecordingHandler(request => request.Method == HttpMethod.Get
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new AntiforgeryResponse("test-token")) }
            : new HttpResponseMessage(HttpStatusCode.OK));
        var client = new SessionClient(new HttpClient(handler) { BaseAddress = new Uri("https://localhost:7138/") });

        var result = await client.SignInAsync(new SignInRequest(1, "student", "password"));

        Assert.True(result);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal("/api/session/login", handler.Requests[1].RequestUri!.AbsolutePath);
        Assert.Equal("test-token", handler.Requests[1].Headers.GetValues("X-LMS-CSRF").Single());
    }

    private sealed class RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Task.FromResult(respond(request));
        }
    }
}
