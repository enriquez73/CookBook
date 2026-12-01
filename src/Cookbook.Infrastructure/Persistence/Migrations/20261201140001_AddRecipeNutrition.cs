using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cookbook.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRecipeNutrition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CaloriesKcal",
                table: "Recipes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "CarbohydratesG",
                table: "Recipes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FatG",
                table: "Recipes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FiberG",
                table: "Recipes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ProteinG",
                table: "Recipes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SaturatedFatG",
                table: "Recipes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SodiumMg",
                table: "Recipes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SugarsG",
                table: "Recipes",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaloriesKcal",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "CarbohydratesG",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "FatG",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "FiberG",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "ProteinG",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "SaturatedFatG",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "SodiumMg",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "SugarsG",
                table: "Recipes");
        }
    }
}
