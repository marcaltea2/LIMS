using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetSamplesFixedSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetSamples] 
	                @Category NVARCHAR(50),
                    @Role NVARCHAR(50),
                    @ClientId INT = NULL,
                    @UserId INT = NULL
                AS
                BEGIN
	                SET NOCOUNT ON;

                    -------------------------------------------------------------------
                    -- RequestForTesting - Client
                    -------------------------------------------------------------------
                    IF @Category = 'RequestForTesting' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            ISNULL(lt.LabTestId, 0) AS LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            '' AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            ISNULL(lt.LTRNumber, '') AS LabTestNumber,
                            'Pending Request' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE coc.ClientId = @ClientId
                          AND lt.SampleId IS NULL
                          AND s.IsReceived = 0;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- RequestForTesting - Tester
                    -------------------------------------------------------------------
                    IF @Category = 'RequestForTesting' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            ISNULL(lt.LabTestId, 0) AS LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            '' AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            ISNULL(lt.LTRNumber, '') AS LabTestNumber,
                            'Pending Request' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE lt.SampleId IS NULL
                          AND s.IsReceived = 0;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- SamplesForTesting - Client
                    -------------------------------------------------------------------
                    IF @Category = 'SamplesForTesting' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            ISNULL(lt.LabTestId, 0) AS LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            '' AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            ISNULL(lt.LTRNumber, '') AS LabTestNumber,
                            'For Testing' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE coc.ClientId = @ClientId
                          AND lt.SampleId IS NULL
                          AND s.IsReceived = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- SamplesForTesting - Tester
                    -------------------------------------------------------------------
                    IF @Category = 'SamplesForTesting' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            ISNULL(lt.LabTestId, 0) AS LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            '' AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            ISNULL(lt.LTRNumber, '') AS LabTestNumber,
                            'For Testing' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE lt.SampleId IS NULL
                          AND s.IsReceived = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- TestedSamples - Tester
                    -------------------------------------------------------------------
                    IF @Category = 'TestedSamples' AND @Role = 'Tester'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'Tested' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsCertified = 0;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- ReportsForCertification - Certifier
                    -------------------------------------------------------------------
                    IF @Category = 'ReportsForCertification' AND @Role = 'Certifier'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'For Certification' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsCertified = 0
                          AND lt.CertifiedById = @UserId
						  AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- ReportsForCertification - Client
                    -------------------------------------------------------------------
                    IF @Category = 'ReportsForCertification' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'For Certification' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE coc.ClientId = @ClientId
                          AND lt.IsCertified = 0
						  AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- CertifiedReports - Certifier
                    -------------------------------------------------------------------
                    IF @Category = 'CertifiedReports' AND @Role = 'Certifier'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'Certified' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsCertified = 1
                          AND lt.IsApproved = 0
                          AND lt.CertifiedById = @UserId
						  AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- ReportsForApproval - Approver
                    -------------------------------------------------------------------
                    IF @Category = 'ReportsForApproval' AND @Role = 'Approver'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'For Approval' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsCertified = 1
                          AND lt.IsApproved = 0
                          AND lt.ApprovedById = @UserId
						  AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- ReportsForApproval - Client
                    -------------------------------------------------------------------
                    IF @Category = 'ReportsForApproval' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'For Approval' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE coc.ClientId = @ClientId
                          AND lt.IsCertified = 1
                          AND lt.IsApproved = 0
						  AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- ApprovedReports - Multiple Roles (Approver, Admin, Tester, Certifier)
                    -------------------------------------------------------------------
                    IF @Category = 'ApprovedReports' AND @Role IN ('Approver', 'Admin', 'Tester', 'Certifier')
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'Approved' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsApproved = 1 AND lt.IsArchived = 0 AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- ApprovedReports - Client
                    -------------------------------------------------------------------
                    IF @Category = 'ApprovedReports' AND @Role = 'Client'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'Approved' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE coc.ClientId = @ClientId
                          AND lt.IsApproved = 1 AND lt.IsArchived = 0 AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- ArchivedReports - Admin
                    -------------------------------------------------------------------
                    IF @Category = 'ArchivedReports' AND @Role = 'Admin'
                    BEGIN
                        SELECT 
                            s.SampleId,
                            lt.LabTestId,
                            s.COCId,
                            c.ClientName,
                            p.ProductName,
                            s.SampleSource,
                            s.SampledDate,
                            s.Quantity,
                            createdUser.FirstName + ' ' + createdUser.LastName AS RequestedBy,
                            tester.FirstName + ' ' + tester.LastName AS TestedBy,
                            s.StatusId,
                            ss.StatusName AS [Status],
                            lt.LTRNumber AS LabTestNumber,
                            'Archived' AS RequestStatus,
                            s.Remarks
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsArchived = 1 AND lt.IsActive = 1;
                        RETURN;
                    END

                    -------------------------------------------------------------------
                    -- Default fallback
                    -------------------------------------------------------------------
                    SELECT TOP 0
                        s.SampleId,
                        0 AS LabTestId,
                        s.COCId,
                        '' AS ClientName,
                        '' AS ProductName,
                        s.SampleSource,
                        s.SampledDate,
                        s.Quantity,
                        '' AS RequestedBy,
                        '' AS TestedBy,
                        s.StatusId,
                        '' AS [Status],
                        '' AS LabTestNumber,
                        '' AS RequestStatus,
                        '' AS Remarks
                    FROM Samples s;
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "11d5636a-a6d4-4ac3-b045-7b1dc941b32f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7aa1a344-09ec-4298-bb7f-096c8800e7b9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "85d4f0c9-fce3-4a31-aaac-0b102e294bc4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "463adcc5-46e7-49c9-ab3e-cf0ecd9b2971");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "00b7039b-3d73-4282-afa4-0bb1d7a4647e");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetSamples];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "0d7afa03-813e-444e-a408-492cf49452fb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e48b1d55-bb74-4421-a7a9-702832f28b7f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "546ab429-46ad-473e-b710-527b4f55dff6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e668442a-ccf5-403d-b01e-f6a2c425cb28");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "54f3755b-dc7d-4a5a-bb4b-058d7406e2f2");
        }
    }
}
