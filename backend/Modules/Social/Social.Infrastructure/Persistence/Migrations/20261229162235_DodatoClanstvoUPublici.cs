using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DodatoClanstvoUPublici : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AudienceMemberships",
                schema: "social",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TouristId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OriginTourId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LeftAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AudienceMemberships", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeclinedAudienceOffers",
                schema: "social",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TouristId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    TourCompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeclinedAudienceOffers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AudienceMemberships_TouristId_AuthorId",
                schema: "social",
                table: "AudienceMemberships",
                columns: new[] { "TouristId", "AuthorId" },
                unique: true,
                filter: "\"LeftAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DeclinedAudienceOffers_TouristId_AuthorId_TourCompletedAt",
                schema: "social",
                table: "DeclinedAudienceOffers",
                columns: new[] { "TouristId", "AuthorId", "TourCompletedAt" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AudienceMemberships",
                schema: "social");

            migrationBuilder.DropTable(
                name: "DeclinedAudienceOffers",
                schema: "social");
        }
    }
}
