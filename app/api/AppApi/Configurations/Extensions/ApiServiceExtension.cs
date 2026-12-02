using Application.Workflows;
using Infrastructure.Persistence.DependencyInjection;

using Application.DependencyInjection;
using Infrastructure.Security.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Threading.RateLimiting;

namespace AppApi.Configurations.Extensions;

public static class ApiServiceExtension
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {

        services.AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
        services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-LMS-CSRF";
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
        });
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            options.Cookie.Name = "Lms.Session";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = false;
            options.Events.OnValidatePrincipal = ValidateLocalSession.ValidateAsync;
            options.Events.OnRedirectToLogin = context => { context.Response.StatusCode = StatusCodes.Status401Unauthorized; return Task.CompletedTask; };
            options.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = StatusCodes.Status403Forbidden; return Task.CompletedTask; };
        });
        services.AddAuthorization();
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("sign-in", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        });
        var uiOrigins = config.GetSection("UiOrigins").Get<string[]>() ?? [];
        services.AddCors(options => options.AddPolicy("LmsUi", policy =>
        {
            if (uiOrigins.Length > 0)
                policy.WithOrigins(uiOrigins).AllowCredentials().AllowAnyHeader().AllowAnyMethod();
        }));
        services.AddLmsApplication();
        services.AddLmsInfrastructure(config);
        services.AddOpenApi();


        return services;
    }
}
