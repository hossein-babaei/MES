using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class AddCreateAndModifiedTimeToSystemTranslate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "dbo",
                table: "SystemTranslate",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedDateTime",
                schema: "dbo",
                table: "SystemTranslate",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropColumn(
                name: "LastModifiedDateTime",
                schema: "dbo",
                table: "SystemTranslate");
        }
    }
}
