using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemUserUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccessibleFromIpAddesses",
                schema: "dbo",
                table: "SystemUser",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccessibleFromPcNames",
                schema: "dbo",
                table: "SystemUser",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidFrom",
                schema: "dbo",
                table: "SystemUser",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidTo",
                schema: "dbo",
                table: "SystemUser",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WindowsUser",
                schema: "dbo",
                table: "SystemUser",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccessibleFromIpAddesses",
                schema: "dbo",
                table: "SystemUser");

            migrationBuilder.DropColumn(
                name: "AccessibleFromPcNames",
                schema: "dbo",
                table: "SystemUser");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                schema: "dbo",
                table: "SystemUser");

            migrationBuilder.DropColumn(
                name: "ValidTo",
                schema: "dbo",
                table: "SystemUser");

            migrationBuilder.DropColumn(
                name: "WindowsUser",
                schema: "dbo",
                table: "SystemUser");
        }
    }
}
