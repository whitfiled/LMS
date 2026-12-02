/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261201105615_AddLocalCredentials : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "LocalCredentials",
            columns: table => new
            {
                PseudonymId = table.Column<long>(type: "bigint", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                SecurityStamp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                FailedAttempts = table.Column<int>(type: "int", nullable: false),
                LockedUntil = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LocalCredentials", x => x.PseudonymId);
                table.ForeignKey(
                    name: "FK_LocalCredentials_Pseudonyms_PseudonymId",
                    column: x => x.PseudonymId,
                    principalTable: "Pseudonyms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LocalCredentials");
    }
}
