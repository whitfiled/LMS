/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Security;

public sealed class HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor) : ITrustedCurrentUser
{
    public long? UserId => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true &&
        long.TryParse(httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) && userId > 0 ? userId : null;
}
