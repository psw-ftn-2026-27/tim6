using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDismissedRecommendations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DismissedRecommendations",
                schema: "social",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DismisserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DismissedUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DismissedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DismissedRecommendations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DismissedRecommendations_DismisserId_DismissedUserId",
                schema: "social",
                table: "DismissedRecommendations",
                columns: new[] { "DismisserId", "DismissedUserId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DismissedRecommendations",
                schema: "social");
        }
    }
}
