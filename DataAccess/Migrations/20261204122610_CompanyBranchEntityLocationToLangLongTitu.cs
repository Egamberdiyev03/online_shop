using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CompanyBranchEntityLocationToLangLongTitu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "location",
                table: "company_branches");

            migrationBuilder.AddColumn<double>(
                name: "latitude",
                table: "company_branches",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "longitude",
                table: "company_branches",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "latitude",
                table: "company_branches");

            migrationBuilder.DropColumn(
                name: "longitude",
                table: "company_branches");

            migrationBuilder.AddColumn<string>(
                name: "location",
                table: "company_branches",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
