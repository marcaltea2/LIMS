using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetSamplesAddIsReceivedANDIsReturned : Migration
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
                            'Pending Request' AS RequestStatus,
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
                            'Pending Request' AS RequestStatus,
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetSamples];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "071a372e-bd65-487c-a14a-4c0a44e4e529");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "eae99a6c-1203-40de-989d-51b63bd85f11");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "5c0dca58-9fba-4737-b434-c5d3e01eafc3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "2fac958a-e7d7-4529-90e1-9b3780978459");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7ab37b13-50d6-487f-9f35-87ee39102bd4");
        }
    }
}
