using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatNivoIgraca : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "XpAward_Amount",
                schema: "games",
                table: "QuizAttempts",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "XpAward_TotalAfter",
                schema: "games",
                table: "QuizAttempts",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "XpAward_TotalBefore",
                schema: "games",
                table: "QuizAttempts",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastXpAward_Amount",
                schema: "games",
                table: "ChallengeProgresses",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastXpAward_TotalAfter",
                schema: "games",
                table: "ChallengeProgresses",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastXpAward_TotalBefore",
                schema: "games",
                table: "ChallengeProgresses",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExplorerExperiences",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TouristId = table.Column<Guid>(type: "uuid", nullable: false),
                    TotalXp = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExplorerExperiences", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExplorerExperiences_TouristId",
                schema: "games",
                table: "ExplorerExperiences",
                column: "TouristId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExplorerExperiences",
                schema: "games");

            migrationBuilder.DropColumn(
                name: "XpAward_Amount",
                schema: "games",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "XpAward_TotalAfter",
                schema: "games",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "XpAward_TotalBefore",
                schema: "games",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "LastXpAward_Amount",
                schema: "games",
                table: "ChallengeProgresses");

            migrationBuilder.DropColumn(
                name: "LastXpAward_TotalAfter",
                schema: "games",
                table: "ChallengeProgresses");

            migrationBuilder.DropColumn(
                name: "LastXpAward_TotalBefore",
                schema: "games",
                table: "ChallengeProgresses");
        }
    }
}
