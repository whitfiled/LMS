/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Data;
using Domain.Accounts;
using Domain.Authentication;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

if (args.Length != 0 || Console.IsInputRedirected ||
    !string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Use an interactive terminal with ASPNETCORE_ENVIRONMENT=Development and no arguments.");
    return 1;
}

var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("Set LMS_SQLSERVER_CONNECTION before running this tool.");
    return 1;
}

Console.Write("Root account ID: ");
var accountInput = Console.ReadLine();
Console.Write("Existing user ID: ");
var userInput = Console.ReadLine();

if (!long.TryParse(accountInput, out var accountId) || accountId <= 0 ||
    !long.TryParse(userInput, out var userId) || userId <= 0)
{
    Console.Error.WriteLine("Account and user IDs must be positive integers.");
    return 1;
}

Console.Write($"Grant the first development administrator role for account {accountId} to user {userId}. Type GRANT {accountId} {userId} to continue: ");

if (!string.Equals(Console.ReadLine(), $"GRANT {accountId} {userId}", StringComparison.Ordinal))
{
    Console.Error.WriteLine("No administrator was created.");
    return 1;
}

var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;
await using var dbContext = new LmsDbContext(options);
await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

var account = await dbContext.Accounts.SingleOrDefaultAsync(item => item.Id == accountId && item.WorkflowState == AccountState.Active &&
    item.ParentAccountId == null && (item.RootAccountId == null || item.RootAccountId == item.Id));
var user = await dbContext.Users.SingleOrDefaultAsync(item => item.Id == userId && item.WorkflowState == UserState.Registered);
var hasLogin = await dbContext.Pseudonyms.AnyAsync(login => login.UserId == userId && login.WorkflowState == PseudonymState.Active &&
    login.Account.WorkflowState == AccountState.Active && (login.AccountId == accountId || login.Account.RootAccountId == accountId));

if (account is null || user is null || !hasLogin)
{
    Console.Error.WriteLine("An active root account and registered user with an active login in that account are required.");
    return 1;
}

var hasMembership = await dbContext.AccountUsers.AnyAsync(membership => membership.WorkflowState == AccountUserState.Active &&
    (membership.AccountId == accountId || membership.Account.RootAccountId == accountId));

if (hasMembership)
{
    Console.Error.WriteLine("An account membership already exists in this account tree. Use an authorized workflow instead.");
    return 1;
}

var roles = await dbContext.Roles.Where(role => role.RootAccountId == accountId && role.AccountId == null &&
    role.Name == "AccountAdmin" && role.BaseRoleType == RoleBaseType.AccountAdmin && role.WorkflowState == RoleState.BuiltIn).ToListAsync();

if (roles.Count > 1)
{
    Console.Error.WriteLine("Multiple built-in administrator roles exist. Resolve the duplicate roles first.");
    return 1;
}

var now = DateTimeOffset.UtcNow;
var role = roles.SingleOrDefault() ?? new Role
{
    Name = "AccountAdmin",
    RootAccountId = accountId,
    BaseRoleType = RoleBaseType.AccountAdmin,
    WorkflowState = RoleState.BuiltIn,
    CreatedAt = now,
    UpdatedAt = now
};

var matches = role.Id > 0
    ? await dbContext.AccountUsers.Where(membership => membership.AccountId == accountId && membership.UserId == userId && membership.RoleId == role.Id).ToListAsync()
    : [];

if (matches.Count > 1)
{
    Console.Error.WriteLine("Duplicate administrator memberships exist. Resolve the duplicates first.");
    return 1;
}

if (matches.SingleOrDefault() is { } existing)
{
    existing.WorkflowState = AccountUserState.Active;
    existing.UpdatedAt = now;
}
else
{
    dbContext.AccountUsers.Add(new AccountUser
    {
        AccountId = accountId,
        UserId = userId,
        Role = role,
        CreatedAt = now,
        UpdatedAt = now
    });
}

await dbContext.SaveChangesAsync();
await transaction.CommitAsync();
Console.WriteLine($"Development administrator '{user.Name}' created for '{account.Name}'.");
return 0;
