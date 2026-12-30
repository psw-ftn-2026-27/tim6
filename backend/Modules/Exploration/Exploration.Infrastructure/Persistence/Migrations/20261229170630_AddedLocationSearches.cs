using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exploration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedLocationSearches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LocationSearches",
                schema: "exploration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Center_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Center_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Radius_Kilometers = table.Column<int>(type: "integer", nullable: false),
                    Filters_Difficulties = table.Column<string[]>(type: "text[]", nullable: false),
                    Filters_Tags = table.Column<List<string>>(type: "text[]", nullable: false),
                    Filters_PriceRange_Minimum = table.Column<int>(type: "integer", nullable: true),
                    Filters_PriceRange_Maximum = table.Column<int>(type: "integer", nullable: true),
                    ResultCount = table.Column<int>(type: "integer", nullable: false),
                    SearchedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationSearches", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocationSearches",
                schema: "exploration");
        }
    }
}
