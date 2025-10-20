using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetSampleFullNoImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetSampleFull]
	                @SampleId UNIQUEIDENTIFIER
                AS
                BEGIN
	                SET NOCOUNT ON;

                    SELECT * FROM Samples WHERE SampleId = @SampleId;

                    SELECT p.* 
                    FROM Products p 
                    INNER JOIN Samples s ON p.ProductId = s.ProductId
                    WHERE s.SampleId = @SampleId;

                    SELECT pt.* 
                    FROM ProductTypes pt 
                    INNER JOIN Products p ON pt.ProductTypeId = p.ProductTypeId
                    INNER JOIN Samples s ON s.ProductId = p.ProductId
                    WHERE s.SampleId = @SampleId;

                    SELECT st.* 
                    FROM SampleStatuses st 
                    INNER JOIN Samples s ON s.StatusId = st.StatusId
                    WHERE s.SampleId = @SampleId;

                    SELECT coc.* 
                    FROM ChainOfCustodies coc
                    INNER JOIN Samples s ON coc.COCId = s.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT cl.* 
                    FROM Clients cl
                    INNER JOIN ChainOfCustodies coc ON coc.ClientId = cl.ClientId
                    INNER JOIN Samples s ON s.COCId = coc.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT ucoc.Id, ucoc.FirstName, ucoc.MiddleInitial, ucoc.LastName, ucoc.UserName 
                    FROM AspNetUsers ucoc
                    INNER JOIN ChainOfCustodies coc ON coc.CreatedBy = ucoc.id
                    INNER JOIN Samples s ON s.COCId = coc.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT umoc.Id, umoc.FirstName, umoc.MiddleInitial, umoc.LastName, umoc.UserName 
                    FROM AspNetUsers umoc
                    INNER JOIN ChainOfCustodies coc ON coc.ModifiedBy = umoc.id
                    INNER JOIN Samples s ON s.COCId = coc.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT * FROM LaboratoryTests WHERE SampleId = @SampleId;
                    SELECT * FROM RequiredTests WHERE TestId = (SELECT RequiredTestId FROM Samples WHERE SampleId = @SampleId);
                    
					SELECT 
					ret.Id, ret.FirstName, ret.MiddleInitial, ret.LastName, ret.UserName 
					FROM 
					AspNetUsers ret 
					WHERE id = (SELECT ReturnedById FROM Samples WHERE SampleId = @SampleId);

                    SELECT 
					rec.Id, rec.FirstName, rec.MiddleInitial, rec.LastName, rec.UserName 
					FROM 
					AspNetUsers rec 
					WHERE id = (SELECT ReceivedById FROM Samples WHERE SampleId = @SampleId);
                END;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "4f2a0112-7636-4580-8c57-34d8bf8671b1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c2cd133a-5899-4bb0-853e-d8ea8925e29e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a3bfcd4a-fbb8-4a99-9fbb-6fa0c8ccb6d0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "1c5685e2-b17a-44a7-94e8-28f3aa7a00c2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "2f2f7159-9754-494d-b450-4afb901cd52c");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetSampleFull];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "9b717b5d-cfea-4650-8886-854edff74e2a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "a7534e81-9e80-4796-a213-d5b41e7ce4a7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "e7157d1a-c45e-40d1-8aaa-5c6f7942ea01");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c6613308-0bd0-40a4-802c-f3cd9c424158");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "ab013c5d-86a8-4947-80d9-35818f2fa1d5");
        }
    }
}
