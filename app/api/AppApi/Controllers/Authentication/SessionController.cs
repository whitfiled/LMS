/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Globalization;
using System.Security.Claims;
using Application.Authentication;
using Contracts.Authentication;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AppApi.Controllers.Authentication;

[ApiController]
[Route("api/session")]
public sealed class SessionController(SignInWorkflow signIn, ILocalSessionRevoker revoker, IAntiforgery antiforgery) : ControllerBase
{
    [HttpGet("antiforgery")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public ActionResult<AntiforgeryResponse> AntiforgeryToken()
    {
        var token = antiforgery.GetAndStoreTokens(HttpContext).RequestToken;
        return Ok(new AntiforgeryResponse(token ?? throw new InvalidOperationException("Antiforgery token was not generated.")));
    }

    [HttpPost("login")]
    [EnableRateLimiting("sign-in")]
    public async Task<IActionResult> Login([FromBody] SignInRequest request, CancellationToken cancellationToken)
    {
        var login = await signIn.ExecuteAsync(request, cancellationToken);

        if (login is null)
            return Unauthorized(new { message = "Invalid credentials or account unavailable." });

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, login.UserId.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, login.Name),
            new Claim("lms_pseudonym_id", login.PseudonymId.ToString(CultureInfo.InvariantCulture)),
            new Claim("lms_security_stamp", login.SecurityStamp)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return Ok(new SessionResponse(login.UserId, login.Name));
    }

    [HttpGet]
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public ActionResult<SessionResponse> Current() => Ok(new SessionResponse(
        long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture), User.Identity?.Name ?? string.Empty));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        if (!long.TryParse(User.FindFirstValue("lms_pseudonym_id"), out var pseudonymId) || pseudonymId <= 0 ||
            string.IsNullOrEmpty(User.FindFirstValue("lms_security_stamp")))
            return Unauthorized();

        await revoker.RevokeAsync(pseudonymId, User.FindFirstValue("lms_security_stamp")!, cancellationToken);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }
}
