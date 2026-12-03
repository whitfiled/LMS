/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261202114603_AddRoleOverrides : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "RoleOverrides",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Permission = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                Locked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                AppliesToSelf = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                AppliesToDescendants = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                RoleId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoleOverrides", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoleOverrides_Accounts_ContextId",
                    column: x => x.ContextId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RoleOverrides_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RoleOverrides_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_RoleOverrides_ContextId_ContextType_RoleId_Permission",
            table: "RoleOverrides",
            columns: new[] { "ContextId", "ContextType", "RoleId", "Permission" },
            unique: true,
            filter: "[Permission] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RoleOverrides_RoleId",
            table: "RoleOverrides",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_RoleOverrides_RootAccountId",
            table: "RoleOverrides",
            column: "RootAccountId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RoleOverrides");
    }
}
