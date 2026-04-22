using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace livedemomvc.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeFiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContractFilePath",
                table: "Employees",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractOriginalFileName",
                table: "Employees",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfilePicturePath",
                table: "Employees",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContractFilePath",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ContractOriginalFileName",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ProfilePicturePath",
                table: "Employees");
        }
    }
}
