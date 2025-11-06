using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetDashboardCountsInventoryNotIncludeInactiveItem : Migration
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
								WHERE i.IsActive=1 AND (tx.StockIn - tx.StockOut) <= i.CriticalLevel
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
                value: "b0af977d-3284-4369-9263-ff78bf206d1a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "d29dddcf-d0b0-4c59-9079-3497888ed274");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "e89c9407-8769-41c5-a6a9-25ff99bf474a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8044e8b9-5c13-4fc1-a5a2-b764330f0403");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1c6a4195-8035-47f1-bc7b-a40319b724fe");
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
                value: "dc273450-d875-4c13-9f95-84564f92290a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "3a2f33a6-a4b9-4b7a-9dbf-60cf742f4152");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "47b3ffe6-425f-4f44-acef-0048f3eaef6e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "6a6b725b-268d-4444-9d79-bb39e388591f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "96e40adc-c934-4aa1-b815-bc00118f5a0d");
        }
    }
}
