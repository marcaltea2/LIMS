using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetDashboardCountNotIncludeInactive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetDashboardCounts]
                    @ClientId INT = NULL,
                    @UserId INT = NULL,
	                @UserRole NVARCHAR(50)
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    SELECT 
						-- Request for Testing
						CASE
							WHEN @UserRole IN ('Client', 'Tester') THEN
								(SELECT COUNT(*)
									FROM Samples s
									LEFT JOIN LaboratoryTests l ON l.SampleId = s.SampleId
									INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									WHERE l.LabTestId is NULL 
										AND s.IsReceived = 0
										AND c.IsActive = 1
										AND (@ClientId IS NULL OR c.ClientId = @ClientId)
									)
							ELSE 0
						END AS RequestForTesting,
		
						-- Samples for Testing
						CASE
							WHEN @UserRole IN ('Client', 'Tester') THEN
								(SELECT COUNT(*)
									 FROM Samples s
									 LEFT JOIN LaboratoryTests l ON l.SampleId = s.SampleId
									 INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									 WHERE l.LabTestId is NULL 
									   AND s.IsReceived = 1
									   AND c.IsActive = 1
									   AND (@ClientId IS NULL OR c.ClientId = @ClientId)
								)
							ELSE 0
						END AS SamplesForTesting,

						-- Tested Samples
						CASE
							WHEN @UserRole IN ('Tester') THEN
								(SELECT COUNT(*) 
									 FROM LaboratoryTests l
									 INNER JOIN Samples s ON l.SampleId = s.SampleId
									 INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									 WHERE l.IsActive = 1 AND l.IsArchived = 0 
										AND l.IsCertified = 0
										AND l.IsApproved = 0
								)
							ELSE 0
						END AS TestedSamples,

						-- Reports for Certification
						CASE
							WHEN @UserRole IN ('Client', 'Certifier') THEN
								(SELECT COUNT(*) 
									 FROM LaboratoryTests l
									 INNER JOIN Samples s ON l.SampleId = s.SampleId
									 INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									 WHERE l.IsActive = 1 AND l.IsArchived = 0 
										AND l.IsCertified = 0
										AND l.IsApproved = 0
										AND (@ClientId IS NULL OR c.ClientId = @ClientId)
										AND (@UserId IS NULL OR l.CertifiedById = @UserId)
									)
							ELSE 0
						END AS ReportsForCertification,

						-- Certified Reports
						CASE
							WHEN @UserRole IN ('Certifier') THEN
								(SELECT COUNT(*) 
									 FROM LaboratoryTests l
									 INNER JOIN Samples s ON l.SampleId = s.SampleId
									 INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									 WHERE l.IsActive = 1 AND l.IsArchived = 0 
										AND l.IsCertified = 1
										AND (l.CertifiedById = @UserId)
									) 
							ELSE 0
						END AS CertifiedReports,

						-- Reports for Approval
						CASE
							WHEN @UserRole IN ('Client', 'Approver') THEN
								(SELECT COUNT(*) 
									 FROM LaboratoryTests l
									 INNER JOIN Samples s ON l.SampleId = s.SampleId
									 INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									 WHERE l.IsActive = 1 AND l.IsArchived = 0 
										AND l.IsCertified = 1
										AND l.IsApproved = 0
										AND (@ClientId IS NULL OR c.ClientId = @ClientId)
										AND (@UserId IS NULL OR l.ApprovedById = @UserId)
									) 
							ELSE 0
						END AS ReportsForApproval,

						-- Approved Reports
						CASE
							WHEN @UserRole IN ('Admin', 'Client', 'Tester', 'Certifier', 'Approver') THEN
								(SELECT COUNT(*) 
									 FROM LaboratoryTests l
									 INNER JOIN Samples s ON l.SampleId = s.SampleId
									 INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									 WHERE l.IsActive = 1 AND l.IsArchived = 0 
										AND l.IsApproved = 1
										AND (@ClientId IS NULL OR c.ClientId = @ClientId)
									) 
							ELSE 0
						END AS ApprovedReports,

						-- Archived Reports
						CASE
							WHEN @UserRole IN ('Admin') THEN
								(SELECT COUNT(*) 
									 FROM LaboratoryTests l
									 INNER JOIN Samples s ON l.SampleId = s.SampleId
									 INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									 WHERE l.IsActive = 1 AND l.IsArchived = 1 
										AND l.IsApproved = 1
									) 
							ELSE 0
						END AS ArchivedReports,

						-- Number of Stocks
						CASE
							WHEN @UserRole IN ('Admin', 'Tester', 'Certifier', 'Approver') THEN
								(SELECT 
									ISNULL(SUM(CASE WHEN TransactionType = 0 THEN Quantity END), 0)
									- ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Quantity END), 0)
									FROM InventoryTransactions
									WHERE IsActive = 1
								) 
							ELSE 0
						END AS NoOfStocks,

						-- Number of Critical Stocks
						CASE
							WHEN @UserRole IN ('Admin', 'Tester', 'Certifier', 'Approver') THEN
								(SELECT COUNT(*)
									FROM InventoryItems i
									OUTER APPLY
									(
										SELECT 
											ISNULL(SUM(CASE WHEN t.TransactionType = 0 THEN t.Quantity END), 0) AS StockIn,
											ISNULL(SUM(CASE WHEN t.TransactionType = 1 THEN t.Quantity END), 0) AS StockOut
										FROM InventoryTransactions t
										WHERE t.ItemId = i.ItemId AND t.IsActive = 1
									) tx
								WHERE (tx.StockIn - tx.StockOut) <= i.CriticalLevel
								) 
							ELSE 0
						END AS NoOfCriticalStocks,
		
						-- Number of Equipments
						CASE
							WHEN @UserRole IN ('Admin', 'Tester', 'Certifier', 'Approver') THEN
								(SELECT COUNT(*)
									FROM Equipments e
									WHERE e.IsActive=1
								) 
							ELSE 0
						END AS NoOfEquipments
                END;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "135fd94d-a2ec-47e8-b488-5355c4a5576f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "fea09ab9-f33d-44ee-b890-24f1c3ceb54b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "91152b32-d9cf-4371-9cd5-fd325dd60a34");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "709b889e-d2be-4870-931e-8550a162bf6a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "895ecc5a-ecb8-4e12-8fac-6b46b6fb1d88");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetDashboardCounts];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "fe0da8fb-cdc4-4901-a47e-ce098f873de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "ba3cbc03-3861-4dff-88d8-54f5134a1366");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "bb3f6432-dcd8-4761-9ec3-df302cbcb6a5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "d06ed1f1-c3d8-4d1d-b21d-0ba11542b083");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7d23ac0c-73d6-4df9-9cf8-d055369b532a");
        }
    }
}
