using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStoryViewsAndLikes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Likes",
                schema: "social",
                table: "Stories",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Views",
                schema: "social",
                table: "Stories",
                type: "jsonb",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Likes",
                schema: "social",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "Views",
                schema: "social",
                table: "Stories");
        }
    }
}
