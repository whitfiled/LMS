/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Microsoft.Data.SqlClient;
using Xunit;

namespace Infrastructure.Tests.Persistence;

public sealed class LmsSqlServerSchemaContractTests
{
    [Fact]
    public async Task CriticalDomainColumnsRemainNonNullable()
    {
        await using var connection = await OpenConnectionAsync();

        const string query = """
            SELECT t.name + '.' + c.name
            FROM sys.tables t
            INNER JOIN sys.columns c ON c.object_id = t.object_id
            WHERE ((t.name = 'Courses' AND c.name IN ('AccountId', 'RootAccountId', 'EnrollmentTermId', 'Name', 'CourseCode'))
                OR (t.name = 'Submissions' AND c.name IN ('AssignmentId', 'UserId', 'CourseId'))
                OR (t.name = 'RubricCriteria' AND c.name IN ('RubricId', 'RootAccountId', 'CreatedById', 'Order', 'Points')))
              AND c.is_nullable = 1;
            """;

        var nullableColumns = await ReadStringsAsync(connection, query);

        Assert.Empty(nullableColumns);
    }

    [Fact]
    public async Task CriticalIndexesAndForeignKeysRemainPresent()
    {
        await using var connection = await OpenConnectionAsync();

        const string indexQuery = """
            SELECT i.name
            FROM sys.indexes i
            INNER JOIN sys.tables t ON t.object_id = i.object_id
            WHERE i.name IN ('IX_Courses_AccountId_CourseCode', 'IX_Submissions_AssignmentId_UserId', 'IX_Enrollments_UserId');
            """;

        var indexes = await ReadStringsAsync(connection, indexQuery);

        Assert.Equal(3, indexes.Count);

        const string foreignKeyQuery = """
            SELECT fk.name
            FROM sys.foreign_keys fk
            WHERE fk.name IN ('FK_Submissions_Assignments_AssignmentId', 'FK_Submissions_Courses_CourseId', 'FK_Enrollments_Courses_CourseId')
              AND fk.delete_referential_action_desc = 'NO_ACTION';
            """;

        var foreignKeys = await ReadStringsAsync(connection, foreignKeyQuery);

        Assert.Equal(3, foreignKeys.Count);
    }

    private static async Task<SqlConnection> OpenConnectionAsync()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var connection = new SqlConnection(connectionString);

        await connection.OpenAsync();

        return connection;
    }

    private static async Task<List<string>> ReadStringsAsync(SqlConnection connection, string query)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = query;

        await using var reader = await command.ExecuteReaderAsync();
        var values = new List<string>();

        while (await reader.ReadAsync())
            values.Add(reader.GetString(0));

        return values;
    }
}
