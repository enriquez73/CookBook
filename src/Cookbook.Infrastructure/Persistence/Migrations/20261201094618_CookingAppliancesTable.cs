using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cookbook.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Sostituisce l'enum CookingAppliance con la tabella CookingAppliances e migra i collegamenti
    /// delle ricette esistenti (RiceCooker, AirFryer, Stovetop) senza perdere dati.
    /// </summary>
    public partial class CookingAppliancesTable : Migration
    {
        private static readonly Guid RiceCookerId = new("6f1c2a0e-3b7d-4c55-9a10-0d5a1e7b2c01");
        private static readonly Guid AirFryerId = new("6f1c2a0e-3b7d-4c55-9a10-0d5a1e7b2c02");
        private static readonly Guid StovetopId = new("6f1c2a0e-3b7d-4c55-9a10-0d5a1e7b2c03");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CookingAppliances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RequiresCookerFunction = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CookingAppliances", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CookingAppliances_Name",
                table: "CookingAppliances",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CookingAppliances_Slug",
                table: "CookingAppliances",
                column: "Slug",
                unique: true);

            migrationBuilder.InsertData(
                table: "CookingAppliances",
                columns: new[] { "Id", "Slug", "Name", "RequiresCookerFunction" },
                values: new object[,]
                {
                    { RiceCookerId, "rice-cooker", "Cuociriso", true },
                    { AirFryerId, "air-fryer", "Friggitrice ad aria", false },
                    { StovetopId, "stovetop", "Fornello / pentola / padella", false }
                });

            migrationBuilder.AddColumn<Guid>(
                name: "ApplianceId",
                table: "RecipeCookingAppliances",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.Sql("""
                UPDATE "RecipeCookingAppliances"
                SET "ApplianceId" = (
                    SELECT c."Id" FROM "CookingAppliances" AS c
                    WHERE c."Slug" = CASE "RecipeCookingAppliances"."Appliance"
                        WHEN 'RiceCooker' THEN 'rice-cooker'
                        WHEN 'AirFryer' THEN 'air-fryer'
                        WHEN 'Stovetop' THEN 'stovetop'
                    END);
                """);

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeCookingAppliances",
                table: "RecipeCookingAppliances");

            migrationBuilder.DropColumn(
                name: "Appliance",
                table: "RecipeCookingAppliances");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeCookingAppliances",
                table: "RecipeCookingAppliances",
                columns: new[] { "RecipeId", "ApplianceId" });

            migrationBuilder.CreateIndex(
                name: "IX_RecipeCookingAppliances_ApplianceId",
                table: "RecipeCookingAppliances",
                column: "ApplianceId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeCookingAppliances_CookingAppliances_ApplianceId",
                table: "RecipeCookingAppliances",
                column: "ApplianceId",
                principalTable: "CookingAppliances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <summary>
        /// Torna all'enum: le attrezzature create dopo questa migration non hanno un valore equivalente
        /// e i loro collegamenti con le ricette vengono eliminati.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeCookingAppliances_CookingAppliances_ApplianceId",
                table: "RecipeCookingAppliances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeCookingAppliances",
                table: "RecipeCookingAppliances");

            migrationBuilder.DropIndex(
                name: "IX_RecipeCookingAppliances_ApplianceId",
                table: "RecipeCookingAppliances");

            migrationBuilder.AddColumn<string>(
                name: "Appliance",
                table: "RecipeCookingAppliances",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "RecipeCookingAppliances"
                SET "Appliance" = COALESCE((
                    SELECT CASE c."Slug"
                        WHEN 'rice-cooker' THEN 'RiceCooker'
                        WHEN 'air-fryer' THEN 'AirFryer'
                        WHEN 'stovetop' THEN 'Stovetop'
                    END
                    FROM "CookingAppliances" AS c
                    WHERE c."Id" = "RecipeCookingAppliances"."ApplianceId"), '');
                """);

            migrationBuilder.Sql("""DELETE FROM "RecipeCookingAppliances" WHERE "Appliance" = '';""");

            migrationBuilder.DropColumn(
                name: "ApplianceId",
                table: "RecipeCookingAppliances");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeCookingAppliances",
                table: "RecipeCookingAppliances",
                columns: new[] { "RecipeId", "Appliance" });

            migrationBuilder.DropTable(
                name: "CookingAppliances");
        }
    }
}
