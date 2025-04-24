using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CorporateERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Company : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "companies",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    date_only = table.Column<DateTime>(type: "date", nullable: false, defaultValueSql: "CONVERT(date, GETUTCDATE())"),
                    time_only = table.Column<TimeSpan>(type: "time", nullable: false, defaultValueSql: "CONVERT(time, GETUTCDATE())"),
                    company_group_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_companies", x => x.id);
                    table.ForeignKey(
                        name: "FK_companies_company_groups_company_group_id",
                        column: x => x.company_group_id,
                        principalTable: "company_groups",
                        principalColumn: "group_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_companies_company_group_id",
                table: "companies",
                column: "company_group_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "companies");
        }
    }
}
