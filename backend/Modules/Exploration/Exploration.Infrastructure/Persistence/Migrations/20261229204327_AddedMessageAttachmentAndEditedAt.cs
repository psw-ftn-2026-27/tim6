using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exploration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedMessageAttachmentAndEditedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AttachmentReferenceId",
                schema: "exploration",
                table: "ChatMessages",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AttachmentType",
                schema: "exploration",
                table: "ChatMessages",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EditedAt",
                schema: "exploration",
                table: "ChatMessages",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttachmentReferenceId",
                schema: "exploration",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "AttachmentType",
                schema: "exploration",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "EditedAt",
                schema: "exploration",
                table: "ChatMessages");
        }
    }
}
