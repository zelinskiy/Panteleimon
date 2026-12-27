using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace Panteleimon.Application.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227152258_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:CollationDefinition:case_insensitive", "und-u-ks-level2,und-u-ks-level2,icu,False")
            .Annotation("Npgsql:CollationSchemasResolved", true)
            .Annotation("Npgsql:PostgresExtension:postgis", ",,");

        migrationBuilder.CreateTable(
            name: "operational_areas",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Boundary = table.Column<Polygon>(type: "geography (polygon, 4326)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_operational_areas", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Owners",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false, collation: "case_insensitive")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Owners", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "pharmacies",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                Latitude = table.Column<double>(type: "double precision", nullable: false),
                Longitude = table.Column<double>(type: "double precision", nullable: false)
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

        migrationBuilder.CreateTable(
            name: "docks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                Capacity = table.Column<int>(type: "integer", nullable: false),
                PharmacyId = table.Column<Guid>(type: "uuid", nullable: true),
                Latitude = table.Column<double>(type: "double precision", nullable: false),
                Longitude = table.Column<double>(type: "double precision", nullable: false)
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

        migrationBuilder.CreateIndex(
            name: "IX_Owners_Name",
            table: "Owners",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_pharmacies_OwnerId",
            table: "pharmacies",
            column: "OwnerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "docks");

        migrationBuilder.DropTable(
            name: "operational_areas");

        migrationBuilder.DropTable(
            name: "pharmacies");

        migrationBuilder.DropTable(
            name: "Owners");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:CollationDefinition:case_insensitive", "und-u-ks-level2,und-u-ks-level2,icu,False")
            .OldAnnotation("Npgsql:CollationSchemasResolved", true)
            .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
    }
}
