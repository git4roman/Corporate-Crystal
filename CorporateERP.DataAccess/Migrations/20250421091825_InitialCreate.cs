using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CorporateERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "company_groups",
                columns: table => new
                {
                    group_id = table.Column<int>(type: "int", maxLength: 100, nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    group_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    date_only = table.Column<DateTime>(type: "date", nullable: false, defaultValueSql: "CONVERT(date, GETUTCDATE())"),
                    time_only = table.Column<TimeSpan>(type: "time", nullable: false, defaultValueSql: "CONVERT(time, GETUTCDATE())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_groups", x => x.group_id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "company_groups");
        }
    }
}
