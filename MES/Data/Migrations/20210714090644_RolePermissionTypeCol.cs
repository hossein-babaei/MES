using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Data.Migrations
{
    public partial class RolePermissionTypeCol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RolePermissionType",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RolePermissionType",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");
        }
    }
}
