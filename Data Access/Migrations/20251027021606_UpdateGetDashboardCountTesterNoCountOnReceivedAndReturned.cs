using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetDashboardCountTesterNoCountOnReceivedAndReturned : Migration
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
							WHEN @UserRole = 'Client' THEN
								(
									SELECT COUNT(*)
									FROM Samples s
									LEFT JOIN LaboratoryTests l ON l.SampleId = s.SampleId
									INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									WHERE l.LabTestId IS NULL
										AND s.IsReceived = 0
										AND c.IsActive = 1
										AND (@ClientId IS NULL OR c.ClientId = @ClientId)
								)
        
							WHEN @UserRole = 'Tester' THEN
								(
									SELECT COUNT(*)
									FROM Samples s
									LEFT JOIN LaboratoryTests l ON l.SampleId = s.SampleId
									INNER JOIN ChainOfCustodies c ON s.COCId = c.COCId
									WHERE l.LabTestId IS NULL
										AND s.IsReceived = 0
										AND s.IsReturned = 0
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
                value: "fb5baa5d-42c1-4ade-95c9-d5fa7a3727ae");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "28ae0f95-8eab-4fda-ae30-a52b4e8c9ca8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "363f3df8-12e0-468b-8479-7097ee659545");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "aafa0e52-abca-42c3-8ac9-4a6dba01a55c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "6a9f8249-cc99-402d-985f-d50098df9ac2");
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
                value: "7d5a608d-45f8-4077-b075-329941b99c34");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "4ff4536c-4f34-47e6-907e-6632d890a4fd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "00165df9-d462-42b8-90a5-9ff3e685750d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c63b37c0-533b-46aa-9f42-954fdde78af0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "5115d78f-b002-43d1-8181-1d826ac38e97");
        }
    }
}
