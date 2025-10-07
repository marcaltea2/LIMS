using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetDashboardCountsSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetDashboardCounts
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
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f4801def-9853-4e0b-bd1f-24a680e008d0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e7ad8dd9-9f03-48d5-9301-d99732bee9ea");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "b3667730-8625-4c53-9de2-877a0577c8ca");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "fed558f2-9483-4461-8fd3-73ce977a65a5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "b83cb680-717d-46c4-adb0-e994f1ccba84");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetDashboardCounts");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "4d8d8ae8-5ab4-456d-bba8-cf1b8c8f1b56");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "a25c616b-24ab-4986-9c3e-63a5c528fcdf");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "843dadf2-1b63-4ab3-a0c7-7e9c698f791e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "53ec1385-0f66-40a8-8c96-4b0afff8a618");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "5118616c-956d-4815-a79f-80513281d801");
        }
    }
}
