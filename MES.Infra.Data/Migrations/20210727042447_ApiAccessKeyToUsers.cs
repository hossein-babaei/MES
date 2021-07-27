using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ApiAccessKeyToUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApiAccessKey",
                schema: "dbo",
                table: "SystemUser",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApiAccessKeyGenerateTime",
                schema: "dbo",
                table: "SystemUser",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApiAccessKey",
                schema: "dbo",
                table: "SystemUser");

            migrationBuilder.DropColumn(
                name: "ApiAccessKeyGenerateTime",
                schema: "dbo",
                table: "SystemUser");
        }
    }
}
