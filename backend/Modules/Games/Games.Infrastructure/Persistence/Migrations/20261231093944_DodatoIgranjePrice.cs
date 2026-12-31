using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatoIgranjePrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StoryPlays",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExplorerId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    XpAward_Amount = table.Column<int>(type: "integer", nullable: true),
                    XpAward_TotalBefore = table.Column<int>(type: "integer", nullable: true),
                    XpAward_TotalAfter = table.Column<int>(type: "integer", nullable: true),
                    XpAward_Coins = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoryPlays", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StoryEpisodePlays",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EpisodeId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnlockedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StoryPlayId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoryEpisodePlays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoryEpisodePlays_StoryPlays_StoryPlayId",
                        column: x => x.StoryPlayId,
                        principalSchema: "games",
                        principalTable: "StoryPlays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StoryEpisodePlays_StoryPlayId_EpisodeId",
                schema: "games",
                table: "StoryEpisodePlays",
                columns: new[] { "StoryPlayId", "EpisodeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StoryPlays_StoryId_ExplorerId",
                schema: "games",
                table: "StoryPlays",
                columns: new[] { "StoryId", "ExplorerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StoryEpisodePlays",
                schema: "games");

            migrationBuilder.DropTable(
                name: "StoryPlays",
                schema: "games");
        }
    }
}
