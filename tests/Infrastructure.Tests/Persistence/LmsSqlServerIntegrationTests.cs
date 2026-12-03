/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Persistence;

public sealed class LmsSqlServerIntegrationTests
{
    [Fact]
    public async Task AppliedSchemaContainsTheLmsMigrationAndMappedTables()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var dbContext = new LmsDbContext(options);

        if (!await dbContext.Database.CanConnectAsync())
            Assert.Fail("The configured SQL Server database is not available.");

        var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();

        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_InitialSqlServer", StringComparison.Ordinal));
        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_AddModuleEvaluationData", StringComparison.Ordinal));
        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_CorrectModuleRequirementIdentity", StringComparison.Ordinal));
        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_AddLocalCredentials", StringComparison.Ordinal));
        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_AddUserNavigationPreference", StringComparison.Ordinal));
        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_AddRoleOverrides", StringComparison.Ordinal));

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0 AND name <> '__EFMigrationsHistory';";

        var tableCount = Convert.ToInt32(await command.ExecuteScalarAsync());

        Assert.Equal(58, tableCount);
    }
}
