using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatiNovciciIPrice : Migration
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
                    TouristId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoinAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stories",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Xp = table.Column<int>(type: "integer", nullable: false),
                    ReleaseGapInDays = table.Column<int>(type: "integer", nullable: false),
                    FinalText = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FirstPublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stories", x => x.Id);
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

            migrationBuilder.CreateTable(
                name: "StoryEpisodes",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    StoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoryEpisodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoryEpisodes_Stories_StoryId",
                        column: x => x.StoryId,
                        principalSchema: "games",
                        principalTable: "Stories",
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

            migrationBuilder.CreateIndex(
                name: "IX_StoryEpisodes_StoryId",
                schema: "games",
                table: "StoryEpisodes",
                column: "StoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoinChanges",
                schema: "games");

            migrationBuilder.DropTable(
                name: "StoryEpisodes",
                schema: "games");

            migrationBuilder.DropTable(
                name: "CoinAccounts",
                schema: "games");

            migrationBuilder.DropTable(
                name: "Stories",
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
