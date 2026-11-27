using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panteleimon.Application.Migrations;

/// <inheritdoc />
public partial class _20261127130825_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "owners",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_owners", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_owners_Name",
            table: "owners",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "owners");
    }
}
