using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class NavigationMapUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsChild",
                schema: "dbo",
                table: "NavigationMap",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<HierarchyId>(
                name: "TreeId",
                schema: "dbo",
                table: "NavigationMap",
                type: "hierarchyid",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "NavigationMapType",
                keyColumn: "Id",
                keyValue: 1L,
                column: "RowId",
                value: "072256ca-ff84-4b8f-814e-c5c6f994f19a");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 1L,
                column: "RowId",
                value: "409f398b-5efd-4ab2-bd0c-36106b069fa6");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 2L,
                column: "RowId",
                value: "3f41223e-8e23-4d04-b2f4-cd109acf7ae8");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsChild",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropColumn(
                name: "TreeId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "NavigationMapType",
                keyColumn: "Id",
                keyValue: 1L,
                column: "RowId",
                value: "52337fa0-131a-4030-a523-1059504cf859");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 1L,
                column: "RowId",
                value: "2b8150b2-25c3-40d8-824e-b558271b036d");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 2L,
                column: "RowId",
                value: "714c8270-d8fb-42f4-ba08-f0700381bb6b");
        }
    }
}
