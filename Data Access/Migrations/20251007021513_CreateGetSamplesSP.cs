using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetSamplesSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetSamples
                    @Category NVARCHAR(50),
                    @Role NVARCHAR(50),
                    @ClientId INT = NULL,
                    @UserId INT = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    -- RequestForTesting - Client
                    IF @Category = 'RequestForTesting' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE coc.ClientId = @ClientId
                            AND NOT EXISTS (SELECT 1 FROM LaboratoryTests lt WHERE lt.SampleId = s.SampleId)
                            AND s.IsReceived = 0;
                        RETURN;
                    END

                    -- RequestForTesting - Tester
                    IF @Category = 'RequestForTesting' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE NOT EXISTS (SELECT 1 FROM LaboratoryTests lt WHERE lt.SampleId = s.SampleId)
                            AND s.IsReceived = 0;
                        RETURN;
                    END

                    -- SamplesForTesting - Client
                    IF @Category = 'SamplesForTesting' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            rb.Username AS ReceivedByUsername
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        LEFT JOIN Users rb ON s.ReceivedById = rb.UserId
                        WHERE coc.ClientId = @ClientId
                            AND NOT EXISTS (SELECT 1 FROM LaboratoryTests lt WHERE lt.SampleId = s.SampleId)
                            AND s.IsReceived = 1;
                        RETURN;
                    END

                    -- SamplesForTesting - Tester
                    IF @Category = 'SamplesForTesting' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            rb.Username AS ReceivedByUsername
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        LEFT JOIN Users rb ON s.ReceivedById = rb.UserId
                        WHERE NOT EXISTS (SELECT 1 FROM LaboratoryTests lt WHERE lt.SampleId = s.SampleId)
                            AND s.IsReceived = 1;
                        RETURN;
                    END

                    -- TestedSamples - Tester
                    IF @Category = 'TestedSamples' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE lt.IsCertified = 0;
                        RETURN;
                    END

                    -- ReportsForCertification - Certifier
                    IF @Category = 'ReportsForCertification' AND @Role = 'Certifier'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.CertifiedById
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE lt.IsCertified = 0
                            AND lt.CertifiedById = @UserId;
                        RETURN;
                    END

                    -- ReportsForCertification - Client
                    IF @Category = 'ReportsForCertification' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE coc.ClientId = @ClientId
                            AND lt.IsCertified = 0;
                        RETURN;
                    END

                    -- CertifiedReports - Certifier
                    IF @Category = 'CertifiedReports' AND @Role = 'Certifier'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.IsApproved,
                            lt.CertifiedById
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE lt.IsCertified = 1
                            AND lt.IsApproved = 0
                            AND lt.CertifiedById = @UserId;
                        RETURN;
                    END

                    -- ReportsForApproval - Approver
                    IF @Category = 'ReportsForApproval' AND @Role = 'Approver'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.IsApproved,
                            lt.ApprovedById
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE lt.IsCertified = 1
                            AND lt.IsApproved = 0
                            AND lt.ApprovedById = @UserId;
                        RETURN;
                    END

                    -- ReportsForApproval - Client
                    IF @Category = 'ReportsForApproval' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE coc.ClientId = @ClientId
                            AND lt.IsCertified = 1
                            AND lt.IsApproved = 0;
                        RETURN;
                    END

                    -- ApprovedReports - Multiple Roles (Approver, Admin, Tester, Certifier)
                    IF @Category = 'ApprovedReports' AND @Role IN ('Approver', 'Admin', 'Tester', 'Certifier')
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE lt.IsApproved = 1;
                        RETURN;
                    END

                    -- ApprovedReports - Client
                    IF @Category = 'ApprovedReports' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
                        WHERE coc.ClientId = @ClientId
                            AND lt.IsApproved = 1;
                        RETURN;
                    END

                    -- ArchivedReports - Admin
                    IF @Category = 'ArchivedReports' AND @Role = 'Admin'
                    BEGIN
                        SELECT 
                            s.*,
                            coc.ClientId,
                            p.ProductName,
                            ss.StatusName,
                            rt.TestName AS RequiredTestName,
                            lt.TestId,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustody coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatus ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.RequiredTestId
		                WHERE lt.IsArchived=1;
                        RETURN;
                    END

                    -- If no matching category/role combination found
                    SELECT s.*
                    FROM Samples s
                    WHERE 1 = 0;
                END
            ");
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "c095ea98-c807-4e60-8f67-a7b4836cbd37");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "84a075d3-11c8-480c-a6e4-5ceb798e6099");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a7aa70e0-64fa-491c-ae22-2d58e08e38d9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c63eab50-7e03-44ce-8875-53cb54edaba7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "28f4d717-72ea-4d8e-8489-b24217d3e3c0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetSamples");
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f809a7ad-34e9-4c85-a431-2f2aff50930e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "d782ecf7-d289-4f08-a025-28f3c669a894");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "f65cc966-326d-48ab-8e45-120392465550");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "5e37342a-5482-46e5-880a-801e34bc7d68");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "251f41ff-1bb7-4757-b8b9-94bcef57976a");
        }
    }
}
