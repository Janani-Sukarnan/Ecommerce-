
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceManagementSystem.API.Migrations
{
    public partial class AddProductSearchIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_Products_Price'
                      AND object_id = OBJECT_ID('dbo.Products')
                )
                CREATE INDEX [IX_Products_Price]
                ON [dbo].[Products] ([Price]);
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_Products_ProductName'
                      AND object_id = OBJECT_ID('dbo.Products')
                )
                CREATE INDEX [IX_Products_ProductName]
                ON [dbo].[Products] ([ProductName]);
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_Price",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_ProductName",
                table: "Products");
        }
    }
}
