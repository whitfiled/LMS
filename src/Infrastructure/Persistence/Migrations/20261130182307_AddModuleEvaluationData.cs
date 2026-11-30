/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261130182307_AddModuleEvaluationData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ContextModuleCompletionRequirements",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextModuleId = table.Column<long>(type: "bigint", nullable: false),
                Type = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                MinScore = table.Column<double>(type: "float", nullable: true),
                MinPercentage = table.Column<double>(type: "float", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContextModuleCompletionRequirements", x => new { x.ContextModuleId, x.Id });
                table.ForeignKey(
                    name: "FK_ContextModuleCompletionRequirements_ContextModules_ContextModuleId",
                    column: x => x.ContextModuleId,
                    principalTable: "ContextModules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ContextModuleItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextModuleId = table.Column<long>(type: "bigint", nullable: false),
                ContentId = table.Column<long>(type: "bigint", nullable: true),
                ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                CompletionRequired = table.Column<bool>(type: "bit", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContextModuleItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_ContextModuleItems_ContextModules_ContextModuleId",
                    column: x => x.ContextModuleId,
                    principalTable: "ContextModules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ContextModulePrerequisites",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextModuleId = table.Column<long>(type: "bigint", nullable: false),
                PrerequisiteModuleId = table.Column<long>(type: "bigint", nullable: false),
                Type = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContextModulePrerequisites", x => new { x.ContextModuleId, x.Id });
                table.ForeignKey(
                    name: "FK_ContextModulePrerequisites_ContextModules_ContextModuleId",
                    column: x => x.ContextModuleId,
                    principalTable: "ContextModules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ContextModuleItems_ContextModuleId_Position",
            table: "ContextModuleItems",
            columns: new[] { "ContextModuleId", "Position" });

        migrationBuilder.CreateIndex(
            name: "IX_ContextModulePrerequisites_PrerequisiteModuleId",
            table: "ContextModulePrerequisites",
            column: "PrerequisiteModuleId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ContextModuleCompletionRequirements");

        migrationBuilder.DropTable(
            name: "ContextModuleItems");

        migrationBuilder.DropTable(
            name: "ContextModulePrerequisites");
    }
}
