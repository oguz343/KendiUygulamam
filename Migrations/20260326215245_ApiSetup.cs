using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KendiUygulamam.Migrations
{
    /// <inheritdoc />
    public partial class ApiSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Class", "PhoneNumber", "Surname" },
                values: new object[] { "12/A", "(555) 111 22 33", "Bolat" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Class", "PhoneNumber", "Surname" },
                values: new object[] { "12-A", "5551112233", "Yılmaz" });
        }
    }
}
