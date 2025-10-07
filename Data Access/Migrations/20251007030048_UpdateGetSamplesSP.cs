using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetSamplesSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE sp_GetSamples
                    @Category NVARCHAR(50),
                    @Role NVARCHAR(50),
                    @ClientId INT = NULL,
                    @UserId INT = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    IF @Category = 'RequestForTesting' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            ISNULL(lt.LabTestId, 0) AS LabTestId,
                            s.COCId,
                            cl.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            (req.FirstName + ' ' + req.LastName) AS RequestedBy,
                            '' AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS Status,
                            ISNULL(lt.LTRNumber, '') AS LabTestNumber,
                            'Pending Receipt' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients cl ON coc.ClientId = cl.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers req ON coc.CreatedBy = req.Id
                        LEFT JOIN LaboratoryTests lt ON s.SampleId = lt.SampleId
                        WHERE coc.ClientId = @ClientId
                          AND lt.SampleId IS NULL
                          AND s.IsReceived = 0;
                    END

                    ELSE IF @Category = 'RequestForTesting' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            ISNULL(lt.LabTestId, 0) AS LabTestId,
                            s.COCId,
                            cl.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            (req.FirstName + ' ' + req.LastName) AS RequestedBy,
                            '' AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS Status,
                            ISNULL(lt.LTRNumber, '') AS LabTestNumber,
                            'Pending Receipt' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients cl ON coc.ClientId = cl.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers req ON coc.CreatedBy = req.Id
                        LEFT JOIN LaboratoryTests lt ON s.SampleId = lt.SampleId
                        WHERE lt.SampleId IS NULL
                          AND s.IsReceived = 0;
                    END

                    ELSE IF @Category = 'SamplesForTesting'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            ISNULL(lt.LabTestId, 0) AS LabTestId,
                            s.COCId,
                            cl.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            (req.FirstName + ' ' + req.LastName) AS RequestedBy,
                            '' AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS Status,
                            ISNULL(lt.LTRNumber, '') AS LabTestNumber,
                            'For Testing' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients cl ON coc.ClientId = cl.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers req ON coc.CreatedBy = req.Id
                        LEFT JOIN LaboratoryTests lt ON s.SampleId = lt.SampleId
                        WHERE lt.SampleId IS NULL
                          AND s.IsReceived = 1;
                    END

                    ELSE IF @Category = 'TestedSamples' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            cl.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            (req.FirstName + ' ' + req.LastName) AS RequestedBy,
                            (tester.FirstName + ' ' + tester.LastName) AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS Status,
                            lt.LTRNumber AS LabTestNumber,
                            CASE 
                                WHEN lt.IsCertified = 1 THEN 'For Approval'
                                ELSE 'For Certification'
                            END AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients cl ON coc.ClientId = cl.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON s.SampleId = lt.SampleId
                        INNER JOIN AspNetUsers req ON coc.CreatedBy = req.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsCertified = 0;
                    END

                    ELSE IF @Category = 'CertifiedReports'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            cl.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            (req.FirstName + ' ' + req.LastName) AS RequestedBy,
                            (tester.FirstName + ' ' + tester.LastName) AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS Status,
                            lt.LTRNumber AS LabTestNumber,
                            CASE 
                                WHEN lt.IsApproved = 1 THEN 'Approved'
                                ELSE 'Certified'
                            END AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients cl ON coc.ClientId = cl.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON s.SampleId = lt.SampleId
                        INNER JOIN AspNetUsers req ON coc.CreatedBy = req.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsCertified = 1 AND lt.IsApproved = 0;
                    END

                    ELSE IF @Category = 'ApprovedReports'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            cl.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            (req.FirstName + ' ' + req.LastName) AS RequestedBy,
                            (tester.FirstName + ' ' + tester.LastName) AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS Status,
                            lt.LTRNumber AS LabTestNumber,
                            'Approved' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients cl ON coc.ClientId = cl.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON s.SampleId = lt.SampleId
                        INNER JOIN AspNetUsers req ON coc.CreatedBy = req.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsApproved = 1;
                    END
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "07cc46bb-9081-4a32-a961-6e8661580572");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "9c503270-ae1a-4c0f-9777-2a475cd7c92a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "9c7158f3-3e32-4646-8fbf-87b5a11d6fd0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "dd0759d7-0f51-4a4d-bccc-c4b11542654b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "357c1fda-df90-4ea3-b7aa-497a112b34ac");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE sp_GetSamples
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
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
                        LEFT JOIN AspNetUsers rb ON s.ReceivedById = rb.id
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
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
                        LEFT JOIN AspNetUsers rb ON s.ReceivedById = rb.id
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.CertifiedById
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.IsApproved,
                            lt.CertifiedById
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.IsApproved,
                            lt.ApprovedById
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
                            lt.TestedById,
                            lt.IsCertified,
                            lt.IsApproved
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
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
    }
}
