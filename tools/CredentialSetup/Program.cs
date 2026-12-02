/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Domain.Accounts;
using Domain.Authentication;
using Domain.Users;
using Infrastructure.Persistence;
using Infrastructure.Security.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var createDevelopmentLogin = args.Length == 1 && args[0] == "--create-development-login";
var pseudonymId = 0L;

if (args.Length != 1 || (!createDevelopmentLogin && (!long.TryParse(args[0], out pseudonymId) || pseudonymId <= 0)) || Console.IsInputRedirected)
{
    Console.Error.WriteLine("Usage: CredentialSetup <existing-pseudonym-id> or --create-development-login (interactive terminal required).");
    return 1;
}

if (createDevelopmentLogin && !string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Creating a development login requires ASPNETCORE_ENVIRONMENT=Development.");
    return 1;
}

var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("Set LMS_SQLSERVER_CONNECTION before running this tool.");
    return 1;
}

var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;

await using var dbContext = new LmsDbContext(options);

Pseudonym? pseudonym;

if (createDevelopmentLogin)
{
    Console.Write("Development account name: ");

    var accountName = Console.ReadLine()?.Trim();

    Console.Write("Display name: ");

    var displayName = Console.ReadLine()?.Trim();

    Console.Write("Username: ");

    var userName = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(accountName) || accountName.Length > 255 ||
        string.IsNullOrWhiteSpace(displayName) || displayName.Length > 255 ||
        string.IsNullOrWhiteSpace(userName) || userName.Length > 255)
    {
        Console.Error.WriteLine("Names and username are required and must not exceed 255 characters.");
        return 1;
    }

    var now = DateTimeOffset.UtcNow;

    var account = new Account { Name = accountName, Uuid = Guid.NewGuid().ToString("N"), CreatedAt = now, UpdatedAt = now };

    var user = new User { Name = displayName, Uuid = Guid.NewGuid().ToString("N"), WorkflowState = UserState.Registered, CreatedAt = now, UpdatedAt = now };

    pseudonym = new Pseudonym { Account = account, User = user, UniqueId = userName, CreatedAt = now, UpdatedAt = now };
}
else
{
    pseudonym = await dbContext.Pseudonyms.Include(item => item.User).Include(item => item.Account)
        .SingleOrDefaultAsync(item => item.Id == pseudonymId);

    if (pseudonym is null || pseudonym.WorkflowState != PseudonymState.Active ||
        pseudonym.User.WorkflowState != UserState.Registered || pseudonym.Account.WorkflowState != AccountState.Active)
    {
        Console.Error.WriteLine("The pseudonym, user, and account must exist and be active.");
        return 1;
    }

    if (await dbContext.LocalCredentials.AnyAsync(item => item.PseudonymId == pseudonymId))
    {
        Console.Error.WriteLine("This pseudonym already has credentials; this tool does not replace passwords.");
        return 1;
    }
}

var password = ReadSecret("Password (at least 12 characters): ");
var confirmation = ReadSecret("Confirm password: ");
if (password.Length < 12 || password.Length > 1024 || password != confirmation)
{
    Console.Error.WriteLine("Passwords must match and contain 12 to 1024 characters.");
    return 1;
}

var credential = new LocalCredential { Pseudonym = pseudonym };
credential.PasswordHash = new PasswordHasher<LocalCredential>().HashPassword(credential, password);
dbContext.LocalCredentials.Add(credential);
await dbContext.SaveChangesAsync();
Console.WriteLine(createDevelopmentLogin
    ? $"Development login created. Account ID: {pseudonym.AccountId}. Username: {pseudonym.UniqueId}."
    : "Credentials created for the existing pseudonym.");
return 0;

static string ReadSecret(string prompt)
{
    Console.Write(prompt);
    var value = new System.Text.StringBuilder();

    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
            break;
        if (key.Key == ConsoleKey.Backspace && value.Length > 0)
            value.Length--;
        else if (!char.IsControl(key.KeyChar))
            value.Append(key.KeyChar);
    }

    Console.WriteLine();
    return value.ToString();
}
