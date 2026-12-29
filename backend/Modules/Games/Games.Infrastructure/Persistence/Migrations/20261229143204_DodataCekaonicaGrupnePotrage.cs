using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodataCekaonicaGrupnePotrage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupHuntRuns",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HuntId = table.Column<Guid>(type: "uuid", nullable: false),
                    Members = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    FormedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupHuntRuns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HuntWaitingRooms",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HuntId = table.Column<Guid>(type: "uuid", nullable: false),
                    MeetingPoint_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    MeetingPoint_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    MinGroupSize = table.Column<int>(type: "integer", nullable: false),
                    MaxGroupSize = table.Column<int>(type: "integer", nullable: false),
                    FormationDeadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuntWaitingRooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HuntWaiters",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TouristId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastSignalAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    HuntWaitingRoomId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuntWaiters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HuntWaiters_HuntWaitingRooms_HuntWaitingRoomId",
                        column: x => x.HuntWaitingRoomId,
                        principalSchema: "games",
                        principalTable: "HuntWaitingRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupHuntRuns_HuntId",
                schema: "games",
                table: "GroupHuntRuns",
                column: "HuntId");

            migrationBuilder.CreateIndex(
                name: "IX_HuntWaiters_HuntWaitingRoomId_TouristId",
                schema: "games",
                table: "HuntWaiters",
                columns: new[] { "HuntWaitingRoomId", "TouristId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HuntWaiters_TouristId",
                schema: "games",
                table: "HuntWaiters",
                column: "TouristId");

            migrationBuilder.CreateIndex(
                name: "IX_HuntWaitingRooms_HuntId",
                schema: "games",
                table: "HuntWaitingRooms",
                column: "HuntId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupHuntRuns",
                schema: "games");

            migrationBuilder.DropTable(
                name: "HuntWaiters",
                schema: "games");

            migrationBuilder.DropTable(
                name: "HuntWaitingRooms",
                schema: "games");
        }
    }
}
