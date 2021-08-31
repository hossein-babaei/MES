using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class PermissionTypeTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.CreateTable(
                name: "SystemSecurityRolePermissionType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    RolePermissionId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSecurityRolePermissionType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSecurityRolePermissionType_SystemSecurityRolePermissions_RolePermissionId",
                        column: x => x.RolePermissionId,
                        principalSchema: "dbo",
                        principalTable: "SystemSecurityRolePermissions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SystemSecurityUserPermissionType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    UserPermissionId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSecurityUserPermissionType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSecurityUserPermissionType_SystemSecurityUserPermissions_UserPermissionId",
                        column: x => x.UserPermissionId,
                        principalSchema: "dbo",
                        principalTable: "SystemSecurityUserPermissions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissionType_RolePermissionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                column: "RolePermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissionType_UserPermissionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                column: "UserPermissionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemSecurityRolePermissionType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemSecurityUserPermissionType",
                schema: "dbo");

            migrationBuilder.AddColumn<string>(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
