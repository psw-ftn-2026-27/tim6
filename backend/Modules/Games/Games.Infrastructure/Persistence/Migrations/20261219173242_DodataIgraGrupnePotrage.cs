using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodataIgraGrupnePotrage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActiveStationNumber",
                schema: "games",
                table: "GroupHuntRuns",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Arrivals",
                schema: "games",
                table: "GroupHuntRuns",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedClues",
                schema: "games",
                table: "GroupHuntRuns",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                schema: "games",
                table: "GroupHuntRuns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FoundStations",
                schema: "games",
                table: "GroupHuntRuns",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "games",
                table: "GroupHuntRuns",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActiveStationNumber",
                schema: "games",
                table: "GroupHuntRuns");

            migrationBuilder.DropColumn(
                name: "Arrivals",
                schema: "games",
                table: "GroupHuntRuns");

            migrationBuilder.DropColumn(
                name: "AssignedClues",
                schema: "games",
                table: "GroupHuntRuns");

            migrationBuilder.DropColumn(
                name: "CompletedAt",
                schema: "games",
                table: "GroupHuntRuns");

            migrationBuilder.DropColumn(
                name: "FoundStations",
                schema: "games",
                table: "GroupHuntRuns");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "games",
                table: "GroupHuntRuns");
        }
    }
}
