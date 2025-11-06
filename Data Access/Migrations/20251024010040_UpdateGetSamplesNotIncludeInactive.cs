using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetSamplesNotIncludeInactive : Migration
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
                            s.Remarks,
							coc.CreatedDate,
							coc.ModifiedDate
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
							coc.ModifiedDate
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
							coc.ModifiedDate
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
							coc.ModifiedDate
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
							lt.ModifiedDate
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
							lt.ModifiedDate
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate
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
                            s.Remarks,
							lt.CreatedDate,
							lt.ModifiedDate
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
                        '' AS Remarks,
						GETDATE() AS CreatedDate,
						NULL AS ModifiedDate
                    FROM Samples s;
                END;
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetSamples];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "787ec8bf-0837-418c-ae79-4fddcd2640cf");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "47cc8a2f-4816-4515-a6f4-1934bd850068");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "49501d4c-0abb-42ed-ab69-212644816ec0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e62a5cea-68b0-4664-b4b9-0140dec71e52");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "859d34c7-6935-4e25-8b8f-cbaf01501e4b");
        }
    }
}
