using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panteleimon.Application.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261204192725_Docks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "docks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                PharmacyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_docks", x => x.Id);
                table.ForeignKey(
                    name: "FK_docks_pharmacies_PharmacyId",
                    column: x => x.PharmacyId,
                    principalTable: "pharmacies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_docks_PharmacyId",
            table: "docks",
            column: "PharmacyId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "docks");
    }
}
