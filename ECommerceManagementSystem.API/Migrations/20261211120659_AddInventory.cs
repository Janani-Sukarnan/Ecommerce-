
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceManagementSystem.API.Migrations
{
    public partial class AddInventory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF OBJECT_ID(N'dbo.Inventory', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Inventory
                    (
                        InventoryId int IDENTITY(1,1) NOT NULL,
                        ProductId int NOT NULL,
                        AvailableStock int NOT NULL,
                        ReorderLevel int NOT NULL
                            CONSTRAINT DF_Inventory_ReorderLevel DEFAULT 10,
                        LastUpdated datetime2 NOT NULL
                            CONSTRAINT DF_Inventory_LastUpdated
                            DEFAULT SYSUTCDATETIME(),

                        CONSTRAINT PK_Inventory
                            PRIMARY KEY (InventoryId),

                        CONSTRAINT CK_Inventory_AvailableStock
                            CHECK (AvailableStock >= 0),

                        CONSTRAINT CK_Inventory_ReorderLevel
                            CHECK (ReorderLevel >= 0),

                        CONSTRAINT FK_Inventory_Products_ProductId
                            FOREIGN KEY (ProductId)
                            REFERENCES dbo.Products(ProductId)
                    );

                    CREATE UNIQUE INDEX IX_Inventory_ProductId
                        ON dbo.Inventory(ProductId);

                    INSERT INTO dbo.Inventory
                        (ProductId, AvailableStock, ReorderLevel, LastUpdated)
                    SELECT
                        ProductId, StockQuantity, 10, SYSUTCDATETIME()
                    FROM dbo.Products;

                    EXEC sys.sp_addextendedproperty
                        @name = N'AddInventoryMigrationCreated',
                        @value = 1,
                        @level0type = N'SCHEMA',
                        @level0name = N'dbo',
                        @level1type = N'TABLE',
                        @level1name = N'Inventory';
                END
                ELSE
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM sys.indexes
                        WHERE object_id = OBJECT_ID(N'dbo.Inventory')
                        AND name = N'UQ_Inventory_ProductId'
                    )
                    AND NOT EXISTS (
                        SELECT 1 FROM sys.indexes
                        WHERE object_id = OBJECT_ID(N'dbo.Inventory')
                        AND name = N'IX_Inventory_ProductId'
                    )
                    BEGIN
                        EXEC sys.sp_rename
                            N'dbo.Inventory.UQ_Inventory_ProductId',
                            N'IX_Inventory_ProductId',
                            N'INDEX';
                    END;

                    
                END;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM sys.extended_properties
                    WHERE name = N'AddInventoryMigrationCreated'
                    AND major_id = OBJECT_ID(N'dbo.Inventory')
                )
                BEGIN
                    DROP TABLE dbo.Inventory;
                END;
            ");
        }
    }
}
