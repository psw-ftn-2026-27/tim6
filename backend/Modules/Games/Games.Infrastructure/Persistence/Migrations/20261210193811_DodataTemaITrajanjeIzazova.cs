using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodataTemaITrajanjeIzazova : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ThemeAndDuration_DurationInMinutes",
                schema: "games",
                table: "Quizzes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThemeAndDuration_Theme",
                schema: "games",
                table: "Quizzes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThemeAndDuration_DurationInMinutes",
                schema: "games",
                table: "LocationChallenges",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThemeAndDuration_Theme",
                schema: "games",
                table: "LocationChallenges",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThemeAndDuration_DurationInMinutes",
                schema: "games",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "ThemeAndDuration_Theme",
                schema: "games",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "ThemeAndDuration_DurationInMinutes",
                schema: "games",
                table: "LocationChallenges");

            migrationBuilder.DropColumn(
                name: "ThemeAndDuration_Theme",
                schema: "games",
                table: "LocationChallenges");
        }
    }
}
