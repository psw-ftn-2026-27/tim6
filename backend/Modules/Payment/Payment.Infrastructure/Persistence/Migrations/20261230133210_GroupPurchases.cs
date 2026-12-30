using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class GroupPurchases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupPurchases",
                schema: "payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Deadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupPurchases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GroupPurchaseParticipants",
                schema: "payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Share_Amount = table.Column<int>(type: "integer", nullable: true),
                    Share_GiftCardId = table.Column<Guid>(type: "uuid", nullable: true),
                    GroupPurchaseId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupPurchaseParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupPurchaseParticipants_GroupPurchases_GroupPurchaseId",
                        column: x => x.GroupPurchaseId,
                        principalSchema: "payment",
                        principalTable: "GroupPurchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupPurchaseParticipants_GroupPurchaseId",
                schema: "payment",
                table: "GroupPurchaseParticipants",
                column: "GroupPurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPurchaseParticipants_UserId",
                schema: "payment",
                table: "GroupPurchaseParticipants",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupPurchaseParticipants",
                schema: "payment");

            migrationBuilder.DropTable(
                name: "GroupPurchases",
                schema: "payment");
        }
    }
}
