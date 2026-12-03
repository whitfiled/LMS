/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Contracts.Accounts;

public sealed record AssignAccountAdministratorRequest(long UserId, long RoleId);

public sealed record AccountAdministratorResponse(long Id, long AccountId, long UserId, long RoleId);
