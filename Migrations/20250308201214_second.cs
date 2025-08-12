using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExpenseBudgetTracker.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "20d3db13-c24e-46fa-9da6-b5d2feb05ad2");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7647fb7c-f4a2-47af-b609-fde05dd430f1");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "66b3d2f7-c900-440b-98cc-23d409d4d45a", null, "Admin", "ADMIN" },
                    { "8d168820-b593-4a92-978f-8a9ebf248d05", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "66b3d2f7-c900-440b-98cc-23d409d4d45a");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8d168820-b593-4a92-978f-8a9ebf248d05");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "20d3db13-c24e-46fa-9da6-b5d2feb05ad2", null, "User", "USER" },
                    { "7647fb7c-f4a2-47af-b609-fde05dd430f1", null, "Admin", "ADMIN" }
                });
        }
    }
}
