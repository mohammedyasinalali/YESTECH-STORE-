using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logistics.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddSellerIdToOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SellerId",
                table: "CustomerOrders",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SellerId",
                table: "CustomerOrders");
        }
    }
}
