/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using System.Net.Http.Json;
using AppApi.Configurations.Extensions;
using AppApi.Configurations.Middleware;
using Application.Authentication;
using Application.Preferences;
using Contracts.Authentication;
using Contracts.Preferences;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace Api.Tests;

public sealed class SessionHttpTests
{
    [Fact]
    public async Task Login_requires_antiforgery_and_issues_a_cookie_with_server_identity()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Lms"] = "Server=localhost;Database=unused" });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddApiServices(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(AppApi.Controllers.Authentication.SessionController).Assembly);
        builder.Services.RemoveAll<ILocalCredentialVerifier>();
        builder.Services.AddSingleton<ILocalCredentialVerifier, StubVerifier>();
        builder.Services.RemoveAll<ILocalSessionRevoker>();
        builder.Services.AddSingleton<ILocalSessionRevoker, StubRevoker>();
        builder.Services.RemoveAll<IUserNavigationPreferenceStore>();
        builder.Services.AddSingleton<IUserNavigationPreferenceStore, StubPreferenceStore>();
        builder.Services.PostConfigure<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            options.Events.OnValidatePrincipal = async context =>
            {
                if (context.HttpContext.RequestServices.GetRequiredService<ILocalSessionRevoker>() is StubRevoker { Revoked: true })
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            });

        await using var app = builder.Build();
        // Simulate HTTPS termination by a trusted local test proxy.
        app.Use((context, next) => { context.Request.Scheme = "https"; return next(); });
        app.UseApiMiddleware();
        await app.StartAsync();
        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        using var client = new HttpClient(new HttpClientHandler
        {
            UseCookies = false,
            UseProxy = false
        }) { BaseAddress = new Uri(address) };

        var login = new SignInRequest(7, "student", "correct-password");
        using var anonymousPreference = await client.GetAsync("api/users/me/navigation-preference");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousPreference.StatusCode);
        using var missingToken = await client.PostAsJsonAsync("api/session/login", login);
        Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);

        using var tokenResponse = await client.GetAsync("api/session/antiforgery");
        Assert.True(tokenResponse.IsSuccessStatusCode, $"Antiforgery endpoint returned {tokenResponse.StatusCode}: {await tokenResponse.Content.ReadAsStringAsync()}");
        var csrfCookie = tokenResponse.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
        var token = (await tokenResponse.Content.ReadFromJsonAsync<AntiforgeryResponse>())!.RequestToken;

        using var wrong = new HttpRequestMessage(HttpMethod.Post, "api/session/login") { Content = JsonContent.Create(login with { Password = "wrong" }) };
        wrong.Headers.Add("Cookie", csrfCookie);
        wrong.Headers.Add("X-LMS-CSRF", token);
        using var wrongResponse = await client.SendAsync(wrong);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongResponse.StatusCode);

        using var request = new HttpRequestMessage(HttpMethod.Post, "api/session/login") { Content = JsonContent.Create(login) };
        request.Headers.Add("Cookie", csrfCookie);
        request.Headers.Add("X-LMS-CSRF", token);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var sessionCookie = response.Headers.GetValues("Set-Cookie").Single(value => value.StartsWith("Lms.Session=", StringComparison.Ordinal));
        Assert.Contains("httponly", sessionCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", sessionCookie, StringComparison.OrdinalIgnoreCase);

        using var current = new HttpRequestMessage(HttpMethod.Get, "api/session");
        current.Headers.Add("Cookie", sessionCookie.Split(';')[0]);
        using var currentResponse = await client.SendAsync(current);
        var session = await currentResponse.Content.ReadFromJsonAsync<SessionResponse>();
        Assert.Equal(42, session!.UserId);
        Assert.Equal("Student", session.Name);

        var sessionCookieHeader = sessionCookie.Split(';')[0];
        using var logoutTokenRequest = new HttpRequestMessage(HttpMethod.Get, "api/session/antiforgery");
        logoutTokenRequest.Headers.Add("Cookie", $"{csrfCookie}; {sessionCookieHeader}");
        using var logoutTokenResponse = await client.SendAsync(logoutTokenRequest);
        var logoutToken = (await logoutTokenResponse.Content.ReadFromJsonAsync<AntiforgeryResponse>())!.RequestToken;

        using var missingPreferenceToken = new HttpRequestMessage(HttpMethod.Put, "api/users/me/navigation-preference") { Content = JsonContent.Create(new UpdateNavigationPreferenceRequest(true)) };
        missingPreferenceToken.Headers.Add("Cookie", $"{csrfCookie}; {sessionCookieHeader}");
        using var rejectedPreference = await client.SendAsync(missingPreferenceToken);
        Assert.Equal(HttpStatusCode.BadRequest, rejectedPreference.StatusCode);

        using var updatePreference = new HttpRequestMessage(HttpMethod.Put, "api/users/me/navigation-preference") { Content = JsonContent.Create(new UpdateNavigationPreferenceRequest(true)) };
        updatePreference.Headers.Add("Cookie", $"{csrfCookie}; {sessionCookieHeader}");
        updatePreference.Headers.Add("X-LMS-CSRF", logoutToken);
        using var updatedPreference = await client.SendAsync(updatePreference);
        Assert.Equal(HttpStatusCode.OK, updatedPreference.StatusCode);
        using var getPreference = new HttpRequestMessage(HttpMethod.Get, "api/users/me/navigation-preference");
        getPreference.Headers.Add("Cookie", sessionCookieHeader);
        using var preferenceResponse = await client.SendAsync(getPreference);
        Assert.True((await preferenceResponse.Content.ReadFromJsonAsync<NavigationPreferenceResponse>())!.CollapseGlobalNav);

        using var logout = new HttpRequestMessage(HttpMethod.Post, "api/session/logout");
        logout.Headers.Add("Cookie", $"{csrfCookie}; {sessionCookieHeader}");
        logout.Headers.Add("X-LMS-CSRF", logoutToken);
        using var logoutResponse = await client.SendAsync(logout);
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        using var replay = new HttpRequestMessage(HttpMethod.Get, "api/session");
        replay.Headers.Add("Cookie", sessionCookieHeader);
        using var replayResponse = await client.SendAsync(replay);
        Assert.Equal(HttpStatusCode.Unauthorized, replayResponse.StatusCode);
    }

    private sealed class StubVerifier : ILocalCredentialVerifier
    {
        public Task<AuthenticatedLogin?> VerifyAsync(long accountId, string userName, string password, CancellationToken cancellationToken) =>
            Task.FromResult<AuthenticatedLogin?>(accountId == 7 && userName == "student" && password == "correct-password"
                ? new AuthenticatedLogin(42, 13, "Student", "test-stamp") : null);
    }

    private sealed class StubPreferenceStore : IUserNavigationPreferenceStore
    {
        private bool collapsed;

        public Task<bool> GetCollapsedAsync(long userId, CancellationToken cancellationToken)
        {
            Assert.Equal(42, userId);
            return Task.FromResult(collapsed);
        }

        public Task SetCollapsedAsync(long userId, bool value, CancellationToken cancellationToken)
        {
            Assert.Equal(42, userId);
            collapsed = value;
            return Task.CompletedTask;
        }
    }

    private sealed class StubRevoker : ILocalSessionRevoker
    {
        public bool Revoked { get; private set; }

        public Task RevokeAsync(long pseudonymId, string securityStamp, CancellationToken cancellationToken)
        {
            Assert.Equal(13, pseudonymId);
            Assert.Equal("test-stamp", securityStamp);
            Revoked = true;
            return Task.CompletedTask;
        }
    }
}
