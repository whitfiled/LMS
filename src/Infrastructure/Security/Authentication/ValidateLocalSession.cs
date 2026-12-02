/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Security.Claims;
using Domain.Accounts;
using Domain.Authentication;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Security.Authentication;

public static class ValidateLocalSession
{
    public static async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        long pseudonymId = 0;
        var validClaims = long.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) && userId > 0 &&
            long.TryParse(principal?.FindFirstValue("lms_pseudonym_id"), out pseudonymId) && pseudonymId > 0;
        var stamp = principal?.FindFirstValue("lms_security_stamp");

        var valid = false;
        if (validClaims && !string.IsNullOrEmpty(stamp))
        {
            var dbContext = context.HttpContext.RequestServices.GetRequiredService<LmsDbContext>();
            valid = await dbContext.LocalCredentials.AsNoTracking().AnyAsync(item =>
                item.PseudonymId == pseudonymId && item.SecurityStamp == stamp && item.Pseudonym.UserId == userId &&
                item.Pseudonym.WorkflowState == PseudonymState.Active && item.Pseudonym.User.WorkflowState == UserState.Registered &&
                item.Pseudonym.Account.WorkflowState == AccountState.Active, context.HttpContext.RequestAborted);
        }

        if (!valid)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
