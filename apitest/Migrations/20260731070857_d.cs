using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace apitest.Migrations
{
    /// <inheritdoc />
    public partial class d : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreateDateTime",
                table: "PaymentType",
                newName: "CreatedDateTime");

            migrationBuilder.RenameColumn(
                name: "CreateDateTime",
                table: "Orders",
                newName: "CreatedDateTime");

            migrationBuilder.RenameColumn(
                name: "CreateDateTime",
                table: "OrderItems",
                newName: "CreatedDateTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedDateTime",
                table: "PaymentType",
                newName: "CreateDateTime");

            migrationBuilder.RenameColumn(
                name: "CreatedDateTime",
                table: "Orders",
                newName: "CreateDateTime");

            migrationBuilder.RenameColumn(
                name: "CreatedDateTime",
                table: "OrderItems",
                newName: "CreateDateTime");
        }
    }
}
