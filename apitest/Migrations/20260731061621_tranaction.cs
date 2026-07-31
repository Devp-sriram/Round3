using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace apitest.Migrations
{
    /// <inheritdoc />
    public partial class tranaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Categories_CategoryID",
                table: "OrderItems");

            migrationBuilder.RenameColumn(
                name: "CategoryID",
                table: "OrderItems",
                newName: "CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_CategoryID",
                table: "OrderItems",
                newName: "IX_OrderItems_CategoryId");

            migrationBuilder.CreateTable(
                name: "PaymentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: false),
                    TransDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TransDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRefunded = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transaction_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transaction_PaymentType_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentType",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_OrderId",
                table: "Transaction",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_PaymentTypeId",
                table: "Transaction",
                column: "PaymentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Categories_CategoryId",
                table: "OrderItems",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Categories_CategoryId",
                table: "OrderItems");

            migrationBuilder.DropTable(
                name: "Transaction");

            migrationBuilder.DropTable(
                name: "PaymentType");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "OrderItems",
                newName: "CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_CategoryId",
                table: "OrderItems",
                newName: "IX_OrderItems_CategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Categories_CategoryID",
                table: "OrderItems",
                column: "CategoryID",
                principalTable: "Categories",
                principalColumn: "Id");
        }
    }
}
