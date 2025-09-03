using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureChainOfCustodyRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "2706c4ab-d75a-432c-9818-ba471b9e1a28");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7e102257-12c2-4c8f-b73a-96b0c96043d6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "0121409c-be6b-440b-8a63-9c1fa4df5025");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "6587a6da-2221-49ce-9705-858399cd4408");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7ccf6ff0-535c-4f37-87bd-ffd98d2c5a51");

            migrationBuilder.CreateIndex(
                name: "IX_ChainOfCustodies_CreatedBy",
                table: "ChainOfCustodies",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ChainOfCustodies_ModifiedBy",
                table: "ChainOfCustodies",
                column: "ModifiedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_ChainOfCustodies_AspNetUsers_CreatedBy",
                table: "ChainOfCustodies",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChainOfCustodies_AspNetUsers_ModifiedBy",
                table: "ChainOfCustodies",
                column: "ModifiedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChainOfCustodies_AspNetUsers_CreatedBy",
                table: "ChainOfCustodies");

            migrationBuilder.DropForeignKey(
                name: "FK_ChainOfCustodies_AspNetUsers_ModifiedBy",
                table: "ChainOfCustodies");

            migrationBuilder.DropIndex(
                name: "IX_ChainOfCustodies_CreatedBy",
                table: "ChainOfCustodies");

            migrationBuilder.DropIndex(
                name: "IX_ChainOfCustodies_ModifiedBy",
                table: "ChainOfCustodies");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "eea5f6a6-8a60-434d-99c8-89443d4fcdb5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "fb7fa9c5-1207-4aec-ad3f-fd44361f4b1d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "4bcc9abe-51b9-4da8-b852-cf66b57f7484");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "34f7214f-5f61-47d9-bd9f-f4700a9e9d58");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "53e77173-b2a7-4582-8251-fb04fc256aca");
        }
    }
}
