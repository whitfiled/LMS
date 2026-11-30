/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261130191915_CorrectModuleRequirementIdentity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM [ContextModuleCompletionRequirements]) THROW 51000, 'Cannot automatically repair module requirement IDs; reconcile existing requirements before applying this migration.', 1;");
        migrationBuilder.DropTable(name: "ContextModuleCompletionRequirements");
        CreateRequirementsTable(migrationBuilder, useIdentity: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM [ContextModuleCompletionRequirements]) THROW 51000, 'Cannot roll back module requirement IDs while requirements exist.', 1;");
        migrationBuilder.DropTable(name: "ContextModuleCompletionRequirements");
        CreateRequirementsTable(migrationBuilder, useIdentity: true);
    }

    private static void CreateRequirementsTable(MigrationBuilder migrationBuilder, bool useIdentity)
    {
        migrationBuilder.CreateTable(
            name: "ContextModuleCompletionRequirements",
            columns: table => new
            {
                ContextModuleId = table.Column<long>(type: "bigint", nullable: false),
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", useIdentity ? "1, 1" : null),
                Type = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                MinScore = table.Column<double>(type: "float", nullable: true),
                MinPercentage = table.Column<double>(type: "float", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContextModuleCompletionRequirements", row => new { row.ContextModuleId, row.Id });
                table.ForeignKey("FK_ContextModuleCompletionRequirements_ContextModules_ContextModuleId", row => row.ContextModuleId,
                    "ContextModules", "Id", onDelete: ReferentialAction.Cascade);
            });
    }
}
