/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Contracts.Authentication;

public sealed record SignInRequest(long AccountId, string UserName, string Password);

public sealed record SessionResponse(long UserId, string Name);

public sealed record AntiforgeryResponse(string RequestToken);
