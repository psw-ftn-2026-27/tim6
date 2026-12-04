using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemovedFollowRequestStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FollowRequests_SenderId",
                schema: "social",
                table: "FollowRequests");

            migrationBuilder.DropIndex(
                name: "IX_FollowRequests_SenderId_RecipientId_Pending",
                schema: "social",
                table: "FollowRequests");

            migrationBuilder.DropColumn(
                name: "RespondedAt",
                schema: "social",
                table: "FollowRequests");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "social",
                table: "FollowRequests");

            migrationBuilder.CreateIndex(
                name: "IX_FollowRequests_SenderId_RecipientId",
                schema: "social",
                table: "FollowRequests",
                columns: new[] { "SenderId", "RecipientId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FollowRequests_SenderId_RecipientId",
                schema: "social",
                table: "FollowRequests");

            migrationBuilder.AddColumn<DateTime>(
                name: "RespondedAt",
                schema: "social",
                table: "FollowRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "social",
                table: "FollowRequests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_FollowRequests_SenderId",
                schema: "social",
                table: "FollowRequests",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowRequests_SenderId_RecipientId_Pending",
                schema: "social",
                table: "FollowRequests",
                columns: new[] { "SenderId", "RecipientId" },
                unique: true,
                filter: "\"Status\" = 'Pending'");
        }
    }
}
