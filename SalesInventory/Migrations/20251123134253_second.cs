using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesInventory.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OrderId",
                table: "Sales",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sales_CategoryId",
                table: "Sales",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_CustomerUniqueId",
                table: "Sales",
                column: "CustomerUniqueId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_PaymentId",
                table: "Sales",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_ProductUniqueId",
                table: "Sales",
                column: "ProductUniqueId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_RegionId",
                table: "Sales",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Categories_CategoryId",
                table: "Sales",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Customers_CustomerUniqueId",
                table: "Sales",
                column: "CustomerUniqueId",
                principalTable: "Customers",
                principalColumn: "CustomerUniqueId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_PaymentMethods_PaymentId",
                table: "Sales",
                column: "PaymentId",
                principalTable: "PaymentMethods",
                principalColumn: "PaymentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Products_ProductUniqueId",
                table: "Sales",
                column: "ProductUniqueId",
                principalTable: "Products",
                principalColumn: "ProductUniqueId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Regions_RegionId",
                table: "Sales",
                column: "RegionId",
                principalTable: "Regions",
                principalColumn: "RegionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Categories_CategoryId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Customers_CustomerUniqueId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_PaymentMethods_PaymentId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Products_ProductUniqueId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Regions_RegionId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_CategoryId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_CustomerUniqueId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_PaymentId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_ProductUniqueId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_RegionId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Sales");
        }
    }
}
