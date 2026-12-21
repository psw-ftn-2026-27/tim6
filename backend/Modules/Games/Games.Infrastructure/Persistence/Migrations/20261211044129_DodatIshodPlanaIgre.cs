using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatIshodPlanaIgre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BonusAward_Amount",
                schema: "games",
                table: "GamePlans",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BonusAward_TotalAfter",
                schema: "games",
                table: "GamePlans",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BonusAward_TotalBefore",
                schema: "games",
                table: "GamePlans",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CompletedByChallengeId",
                schema: "games",
                table: "GamePlans",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndedAt",
                schema: "games",
                table: "GamePlans",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SolvedCount",
                schema: "games",
                table: "GamePlans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalCount",
                schema: "games",
                table: "GamePlans",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BonusAward_Amount",
                schema: "games",
                table: "GamePlans");

            migrationBuilder.DropColumn(
                name: "BonusAward_TotalAfter",
                schema: "games",
                table: "GamePlans");

            migrationBuilder.DropColumn(
                name: "BonusAward_TotalBefore",
                schema: "games",
                table: "GamePlans");

            migrationBuilder.DropColumn(
                name: "CompletedByChallengeId",
                schema: "games",
                table: "GamePlans");

            migrationBuilder.DropColumn(
                name: "EndedAt",
                schema: "games",
                table: "GamePlans");

            migrationBuilder.DropColumn(
                name: "SolvedCount",
                schema: "games",
                table: "GamePlans");

            migrationBuilder.DropColumn(
                name: "TotalCount",
                schema: "games",
                table: "GamePlans");
        }
    }
}
