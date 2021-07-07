using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Data.Migrations
{
    public partial class NavigationMapRelWithRoutes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "RouteId",
                schema: "dbo",
                table: "NavigationMap",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMap_RouteId",
                schema: "dbo",
                table: "NavigationMap",
                column: "RouteId");

            migrationBuilder.AddForeignKey(
                name: "FK_NavigationMap_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "NavigationMap",
                column: "RouteId",
                principalSchema: "dbo",
                principalTable: "SystemSecurityRoutes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NavigationMap_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMap_RouteId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropColumn(
                name: "RouteId",
                schema: "dbo",
                table: "NavigationMap");
        }
    }
}
