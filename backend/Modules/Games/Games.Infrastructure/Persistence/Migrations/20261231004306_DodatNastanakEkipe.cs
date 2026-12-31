using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatNastanakEkipe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TeamOffers",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RunId = table.Column<Guid>(type: "uuid", nullable: false),
                    HuntName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RunMembers = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    HuntCompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    AcceptorsAlreadyTogether = table.Column<bool>(type: "boolean", nullable: false),
                    Acceptances = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamOffers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Teams",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FormedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamMembers",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TouristId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamMembers_Teams_TeamId",
                        column: x => x.TeamId,
                        principalSchema: "games",
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeamMembers_TeamId_TouristId",
                schema: "games",
                table: "TeamMembers",
                columns: new[] { "TeamId", "TouristId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeamMembers_TouristId",
                schema: "games",
                table: "TeamMembers",
                column: "TouristId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamOffers_RunId",
                schema: "games",
                table: "TeamOffers",
                column: "RunId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeamMembers",
                schema: "games");

            migrationBuilder.DropTable(
                name: "TeamOffers",
                schema: "games");

            migrationBuilder.DropTable(
                name: "Teams",
                schema: "games");
        }
    }
}
