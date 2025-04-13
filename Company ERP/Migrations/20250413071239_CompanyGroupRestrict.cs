using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Company_ERP.Migrations
{
    /// <inheritdoc />
    public partial class CompanyGroupRestrict : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_companies_cgroups_c_group_id",
                table: "companies");

            migrationBuilder.AddForeignKey(
                name: "FK_companies_cgroups_c_group_id",
                table: "companies",
                column: "c_group_id",
                principalTable: "cgroups",
                principalColumn: "group_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_companies_cgroups_c_group_id",
                table: "companies");

            migrationBuilder.AddForeignKey(
                name: "FK_companies_cgroups_c_group_id",
                table: "companies",
                column: "c_group_id",
                principalTable: "cgroups",
                principalColumn: "group_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
