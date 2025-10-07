using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetInventoryCategorySummariesSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetInventoryCategorySummaries
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    ;WITH ItemStocks AS
                    (
                        SELECT 
                            i.ItemId,
                            i.CategoryId,
                            c.CategoryName,
                            i.CriticalLevel,
                            -- Calculate stock using conditional aggregation
                            ISNULL(SUM(CASE WHEN t.TransactionType = 0 THEN t.Quantity END), 0) 
                            - ISNULL(SUM(CASE WHEN t.TransactionType = 1 THEN t.Quantity END), 0) AS CurrentStock
                        FROM InventoryItems i
                        INNER JOIN InventoryItemCategories c ON i.CategoryId = c.CategoryId
                        LEFT JOIN InventoryTransactions t ON t.ItemId = i.ItemId AND t.IsActive = 1
                        WHERE i.IsActive = 1
                        GROUP BY i.ItemId, i.CategoryId, c.CategoryName, i.CriticalLevel
                    )
                    SELECT 
                        CategoryId,
                        CategoryName,
                        COUNT(*) AS TotalItems,
                        SUM(CASE WHEN CurrentStock <= CriticalLevel THEN 1 ELSE 0 END) AS CriticalItems
                    FROM ItemStocks
                    GROUP BY CategoryId, CategoryName
                    ORDER BY CategoryName;
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "57de0f29-c804-41af-8c1c-e28e1b239a3a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f4e63262-a5f3-4411-909e-8ac13f0a5812");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "2cbeb031-10a7-4590-bdbd-50f898615654");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c5a9a2e9-f8db-4e26-af59-4e1c2df78d39");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "9506ac29-d9c3-4064-9f82-2481d2e0b4e2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetInventoryCategorySummaries");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "3221654e-b908-4225-88a7-e6cd45be9deb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f0eed2d8-8a20-4f53-ae18-bfc4f73b7144");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "445a1a5b-22c8-45b8-82c1-ea8f60f05bef");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "81b7a5aa-c2de-420d-9916-851481d23b0f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "fa11a5ef-59dc-4b94-b637-35acf0357dda");
        }
    }
}
