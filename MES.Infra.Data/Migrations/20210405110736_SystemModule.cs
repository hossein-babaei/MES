using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemTranslate",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValue: Guid.NewGuid().ToString());

            migrationBuilder.AddColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemLanguage",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValue: Guid.NewGuid().ToString());

            migrationBuilder.AddColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemHelps",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValue: Guid.NewGuid().ToString());

            migrationBuilder.CreateTable(
                name: "SystemModules",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemModules", x => x.Id);
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 1L,
                column: "RowId",
                value: "7ee3e9d9-afa8-4ff6-9a44-c607df45844c");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 2L,
                column: "RowId",
                value: "fd08811d-34b6-46aa-b934-d6ae53d308aa");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemModules",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "RowId",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropColumn(
                name: "RowId",
                schema: "dbo",
                table: "SystemLanguage");

            migrationBuilder.DropColumn(
                name: "RowId",
                schema: "dbo",
                table: "SystemHelps");
        }
    }
}
