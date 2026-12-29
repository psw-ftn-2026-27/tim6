using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exploration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedTourResuming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActivePeriods",
                schema: "exploration",
                table: "TourExecutions",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Segment",
                schema: "exploration",
                table: "RecordedPositions",
                type: "integer",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivePeriods",
                schema: "exploration",
                table: "TourExecutions");

            migrationBuilder.DropColumn(
                name: "Segment",
                schema: "exploration",
                table: "RecordedPositions");
        }
    }
}
