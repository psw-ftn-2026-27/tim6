using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatiNovcici : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovalAward_Coins",
                schema: "games",
                table: "SpotSuggestions",
                type: "integer",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "XpAward_Coins",
                schema: "games",
                table: "QuizAttempts",
                type: "integer",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BonusAward_Coins",
                schema: "games",
                table: "GamePlans",
                type: "integer",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LastXpAward_Coins",
                schema: "games",
                table: "ChallengeProgresses",
                type: "integer",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CoinAccounts",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TouristId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoinAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoinChanges",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<int>(type: "integer", nullable: false),
                    Reason_Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Reason_Name = table.Column<string>(type: "text", nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CoinAccountId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoinChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoinChanges_CoinAccounts_CoinAccountId",
                        column: x => x.CoinAccountId,
                        principalSchema: "games",
                        principalTable: "CoinAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CoinAccounts_TouristId",
                schema: "games",
                table: "CoinAccounts",
                column: "TouristId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoinChanges_CoinAccountId",
                schema: "games",
                table: "CoinChanges",
                column: "CoinAccountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoinChanges",
                schema: "games");

            migrationBuilder.DropTable(
                name: "CoinAccounts",
                schema: "games");

            migrationBuilder.DropColumn(
                name: "ApprovalAward_Coins",
                schema: "games",
                table: "SpotSuggestions");

            migrationBuilder.DropColumn(
                name: "XpAward_Coins",
                schema: "games",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "BonusAward_Coins",
                schema: "games",
                table: "GamePlans");

            migrationBuilder.DropColumn(
                name: "LastXpAward_Coins",
                schema: "games",
                table: "ChallengeProgresses");
        }
    }
}
