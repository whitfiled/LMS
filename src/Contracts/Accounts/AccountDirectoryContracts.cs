/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Contracts.Accounts;

public sealed record AccountSummary(long Id, string Name);

public sealed record AccountDirectoryPage(IReadOnlyList<AccountSummary> Accounts, long? NextAfterId);
