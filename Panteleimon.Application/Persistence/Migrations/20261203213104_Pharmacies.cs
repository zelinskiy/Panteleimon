using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panteleimon.Application.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261203213104_Pharmacies : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_owners",
            table: "owners");

        migrationBuilder.RenameTable(
            name: "owners",
            newName: "Owners");

        migrationBuilder.RenameIndex(
            name: "IX_owners_Name",
            table: "Owners",
            newName: "IX_Owners_Name");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Owners",
            table: "Owners",
            column: "Id");

        migrationBuilder.CreateTable(
            name: "pharmacies",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_pharmacies", x => x.Id);
                table.ForeignKey(
                    name: "FK_pharmacies_Owners_OwnerId",
                    column: x => x.OwnerId,
                    principalTable: "Owners",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_pharmacies_OwnerId",
            table: "pharmacies",
            column: "OwnerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "pharmacies");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Owners",
            table: "Owners");

        migrationBuilder.RenameTable(
            name: "Owners",
            newName: "owners");

        migrationBuilder.RenameIndex(
            name: "IX_Owners_Name",
            table: "owners",
            newName: "IX_owners_Name");

        migrationBuilder.AddPrimaryKey(
            name: "PK_owners",
            table: "owners",
            column: "Id");
    }
}
