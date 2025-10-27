using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetSamplesTesterCantViewReturnedAndReceived : Migration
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
							coc.COCNumber,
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
                            CASE 
								WHEN s.IsReturned = 1 THEN 'Sample Returned'
								ELSE 'Pending Request'
							END AS RequestStatus,
                            s.Remarks,
							coc.CreatedDate,
							coc.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE coc.ClientId = @ClientId
                          AND lt.SampleId IS NULL
                          AND s.IsReceived = 0
						  AND coc.IsActive = 1;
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
							coc.COCNumber,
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
                            CASE 
								WHEN s.IsReturned = 1 THEN 'Sample Returned'
								ELSE 'Pending Request'
							END AS RequestStatus,
                            s.Remarks,
							coc.CreatedDate,
							coc.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE lt.SampleId IS NULL
                          AND s.IsReceived = 0
						  AND s.IsReturned = 0
						  AND coc.IsActive = 1;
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
							coc.COCNumber,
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
                            s.Remarks,
							coc.CreatedDate,
							coc.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE coc.ClientId = @ClientId
                          AND lt.SampleId IS NULL
                          AND s.IsReceived = 1
						  AND coc.IsActive = 1;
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
							coc.COCNumber,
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
                            s.Remarks,
							coc.CreatedDate,
							coc.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
                        FROM Samples s
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        WHERE lt.SampleId IS NULL
                          AND s.IsReceived = 1
						  AND coc.IsActive = 1;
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
                        FROM Samples s
                        INNER JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                        INNER JOIN ChainOfCustodies coc ON s.COCId = coc.COCId
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers tester ON lt.TestedById = tester.Id
                        WHERE lt.IsCertified = 0
							AND lt.IsActive = 1;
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
							coc.COCNumber,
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate,
							s.IsReceived,
							s.DateReceived,
							s.IsReturned,
							s.DateReturned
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
						'' AS COCNumber,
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
                        '' AS Remarks,
						GETDATE() AS CreatedDate,
						NULL AS ModifiedDate,
						s.IsReceived,
						NULL AS DateReceived,
						s.IsReceived,
						NULL AS DateReturned
                    FROM Samples s;
                END;
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetSamples];");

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
    }
}
