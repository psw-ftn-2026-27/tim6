using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatoOdlucivanjeOPredlozima : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovalAward_Amount",
                schema: "games",
                table: "SpotSuggestions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalAward_TotalAfter",
                schema: "games",
                table: "SpotSuggestions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalAward_TotalBefore",
                schema: "games",
                table: "SpotSuggestions",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SpotBankEntries",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SuggestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Location_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Location_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Photos = table.Column<string[]>(type: "text[]", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Clues = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpotBankEntries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SpotBankEntries_SuggestionId",
                schema: "games",
                table: "SpotBankEntries",
                column: "SuggestionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpotBankEntries",
                schema: "games");

            migrationBuilder.DropColumn(
                name: "ApprovalAward_Amount",
                schema: "games",
                table: "SpotSuggestions");

            migrationBuilder.DropColumn(
                name: "ApprovalAward_TotalAfter",
                schema: "games",
                table: "SpotSuggestions");

            migrationBuilder.DropColumn(
                name: "ApprovalAward_TotalBefore",
                schema: "games",
                table: "SpotSuggestions");
        }
    }
}
