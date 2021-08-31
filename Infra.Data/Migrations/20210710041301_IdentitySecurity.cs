using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class IdentitySecurity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                schema: "dbo",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                schema: "dbo",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Message_AspNetUsers_SenderId",
                schema: "dbo",
                table: "Message");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageGroup_AspNetUsers_OwnerUserId",
                schema: "dbo",
                table: "MessageGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageRecipient_AspNetUsers_UserId",
                schema: "dbo",
                table: "MessageRecipient");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageRoomUser_AspNetUsers_UserId",
                schema: "dbo",
                table: "MessageRoomUser");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageUsersStatuses_AspNetUsers_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_SchedulerAction_AspNetUsers_UserId",
                schema: "dbo",
                table: "SchedulerAction");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingMessage_AspNetUsers_SenderId",
                schema: "dbo",
                table: "SupportTicketingMessage");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingSupporter_AspNetUsers_UserId",
                schema: "dbo",
                table: "SupportTicketingSupporter");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemFunction_AspNetUsers_CreatorId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemHelp_AspNetUsers_UserId",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropTable(
                name: "AspNetRoles",
                schema: "dbo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                schema: "dbo",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "dbo",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                schema: "dbo",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                schema: "dbo",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                schema: "dbo",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                schema: "dbo",
                table: "AspNetRoleClaims");

            migrationBuilder.DropColumn(
                name: "Url",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "dbo",
                newName: "SystemUserToken",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "dbo",
                newName: "SystemUser",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "dbo",
                newName: "SystemUserRole",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "dbo",
                newName: "SystemUserLogin",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "dbo",
                newName: "SystemUserClaim",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "dbo",
                newName: "SystemRoleClaim",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "dbo",
                table: "SystemUserRole",
                newName: "IX_SystemUserRole_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "dbo",
                table: "SystemUserLogin",
                newName: "IX_SystemUserLogin_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "dbo",
                table: "SystemUserClaim",
                newName: "IX_SystemUserClaim_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "dbo",
                table: "SystemRoleClaim",
                newName: "IX_SystemRoleClaim_RoleId");

            migrationBuilder.AddColumn<long>(
                name: "RouteId",
                schema: "dbo",
                table: "NavigationMap",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemUserToken",
                schema: "dbo",
                table: "SystemUserToken",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemUser",
                schema: "dbo",
                table: "SystemUser",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemUserRole",
                schema: "dbo",
                table: "SystemUserRole",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemUserLogin",
                schema: "dbo",
                table: "SystemUserLogin",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemUserClaim",
                schema: "dbo",
                table: "SystemUserClaim",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemRoleClaim",
                schema: "dbo",
                table: "SystemRoleClaim",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "SystemRole",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemRole", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSecurityRoutes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControllerName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ActionName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    QueryString = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    FunctionId = table.Column<long>(type: "bigint", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSecurityRoutes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSecurityRoutes_SystemFunction_FunctionId",
                        column: x => x.FunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SystemSecurityUserPermissions",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModuleId = table.Column<long>(type: "bigint", nullable: true),
                    SystemModuleId = table.Column<long>(type: "bigint", nullable: true),
                    SubModuleId = table.Column<long>(type: "bigint", nullable: true),
                    SystemSubModuleId = table.Column<long>(type: "bigint", nullable: true),
                    FunctionId = table.Column<long>(type: "bigint", nullable: true),
                    SystemFunctionId = table.Column<long>(type: "bigint", nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    PermissionType = table.Column<byte>(type: "tinyint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSecurityUserPermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSecurityUserPermissions_SystemFunction_SystemFunctionId",
                        column: x => x.SystemFunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemSecurityUserPermissions_SystemModule_SystemModuleId",
                        column: x => x.SystemModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemModule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemSecurityUserPermissions_SystemSubModule_SystemSubModuleId",
                        column: x => x.SystemSubModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemSubModule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemSecurityUserPermissions_SystemUser_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SystemSecurityRolePermissions",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ApplicationRoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModuleId = table.Column<long>(type: "bigint", nullable: true),
                    SystemModuleId = table.Column<long>(type: "bigint", nullable: true),
                    SubModuleId = table.Column<long>(type: "bigint", nullable: true),
                    SystemSubModuleId = table.Column<long>(type: "bigint", nullable: true),
                    FunctionId = table.Column<long>(type: "bigint", nullable: true),
                    SystemFunctionId = table.Column<long>(type: "bigint", nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    PermissionType = table.Column<byte>(type: "tinyint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSecurityRolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSecurityRolePermissions_SystemFunction_SystemFunctionId",
                        column: x => x.SystemFunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemSecurityRolePermissions_SystemModule_SystemModuleId",
                        column: x => x.SystemModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemModule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemSecurityRolePermissions_SystemRole_ApplicationRoleId",
                        column: x => x.ApplicationRoleId,
                        principalSchema: "dbo",
                        principalTable: "SystemRole",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemSecurityRolePermissions_SystemSubModule_SystemSubModuleId",
                        column: x => x.SystemSubModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemSubModule",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMap_RouteId",
                schema: "dbo",
                table: "NavigationMap",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "dbo",
                table: "SystemRole",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_ApplicationRoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ApplicationRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemSubModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRoutes_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                column: "FunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRoutes_RowId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_ApplicationUserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemSubModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Message_SystemUser_SenderId",
                schema: "dbo",
                table: "Message",
                column: "SenderId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageGroup_SystemUser_OwnerUserId",
                schema: "dbo",
                table: "MessageGroup",
                column: "OwnerUserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageRecipient_SystemUser_UserId",
                schema: "dbo",
                table: "MessageRecipient",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageRoomUser_SystemUser_UserId",
                schema: "dbo",
                table: "MessageRoomUser",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageUsersStatuses_SystemUser_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NavigationMap_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "NavigationMap",
                column: "RouteId",
                principalSchema: "dbo",
                principalTable: "SystemSecurityRoutes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SchedulerAction_SystemUser_UserId",
                schema: "dbo",
                table: "SchedulerAction",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingMessage_SystemUser_SenderId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                column: "SenderId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingSupporter_SystemUser_UserId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemFunction_SystemUser_CreatorId",
                schema: "dbo",
                table: "SystemFunction",
                column: "CreatorId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemHelp_SystemUser_UserId",
                schema: "dbo",
                table: "SystemHelp",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemRoleClaim_SystemRole_RoleId",
                schema: "dbo",
                table: "SystemRoleClaim",
                column: "RoleId",
                principalSchema: "dbo",
                principalTable: "SystemRole",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemUserClaim_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserClaim",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemUserLogin_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserLogin",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemUserRole_SystemRole_RoleId",
                schema: "dbo",
                table: "SystemUserRole",
                column: "RoleId",
                principalSchema: "dbo",
                principalTable: "SystemRole",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemUserRole_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserRole",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemUserToken_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserToken",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Message_SystemUser_SenderId",
                schema: "dbo",
                table: "Message");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageGroup_SystemUser_OwnerUserId",
                schema: "dbo",
                table: "MessageGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageRecipient_SystemUser_UserId",
                schema: "dbo",
                table: "MessageRecipient");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageRoomUser_SystemUser_UserId",
                schema: "dbo",
                table: "MessageRoomUser");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageUsersStatuses_SystemUser_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_NavigationMap_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropForeignKey(
                name: "FK_SchedulerAction_SystemUser_UserId",
                schema: "dbo",
                table: "SchedulerAction");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingMessage_SystemUser_SenderId",
                schema: "dbo",
                table: "SupportTicketingMessage");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingSupporter_SystemUser_UserId",
                schema: "dbo",
                table: "SupportTicketingSupporter");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemFunction_SystemUser_CreatorId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemHelp_SystemUser_UserId",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemRoleClaim_SystemRole_RoleId",
                schema: "dbo",
                table: "SystemRoleClaim");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemUserClaim_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserClaim");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemUserLogin_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserLogin");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemUserRole_SystemRole_RoleId",
                schema: "dbo",
                table: "SystemUserRole");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemUserRole_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserRole");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemUserToken_SystemUser_UserId",
                schema: "dbo",
                table: "SystemUserToken");

            migrationBuilder.DropTable(
                name: "SystemSecurityRolePermissions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemSecurityRoutes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemSecurityUserPermissions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemRole",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMap_RouteId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemUserToken",
                schema: "dbo",
                table: "SystemUserToken");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemUserRole",
                schema: "dbo",
                table: "SystemUserRole");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemUserLogin",
                schema: "dbo",
                table: "SystemUserLogin");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemUserClaim",
                schema: "dbo",
                table: "SystemUserClaim");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemUser",
                schema: "dbo",
                table: "SystemUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemRoleClaim",
                schema: "dbo",
                table: "SystemRoleClaim");

            migrationBuilder.DropColumn(
                name: "RouteId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.RenameTable(
                name: "SystemUserToken",
                schema: "dbo",
                newName: "AspNetUserTokens",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "SystemUserRole",
                schema: "dbo",
                newName: "AspNetUserRoles",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "SystemUserLogin",
                schema: "dbo",
                newName: "AspNetUserLogins",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "SystemUserClaim",
                schema: "dbo",
                newName: "AspNetUserClaims",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "SystemUser",
                schema: "dbo",
                newName: "AspNetUsers",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "SystemRoleClaim",
                schema: "dbo",
                newName: "AspNetRoleClaims",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_SystemUserRole_RoleId",
                schema: "dbo",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_SystemUserLogin_UserId",
                schema: "dbo",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SystemUserClaim_UserId",
                schema: "dbo",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SystemRoleClaim_RoleId",
                schema: "dbo",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.AddColumn<string>(
                name: "Url",
                schema: "dbo",
                table: "SystemFunction",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                schema: "dbo",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                schema: "dbo",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                schema: "dbo",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                schema: "dbo",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "dbo",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                schema: "dbo",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "dbo",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                schema: "dbo",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalSchema: "dbo",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserClaims",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserLogins",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                schema: "dbo",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalSchema: "dbo",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserRoles",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "dbo",
                table: "AspNetUserTokens",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Message_AspNetUsers_SenderId",
                schema: "dbo",
                table: "Message",
                column: "SenderId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageGroup_AspNetUsers_OwnerUserId",
                schema: "dbo",
                table: "MessageGroup",
                column: "OwnerUserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageRecipient_AspNetUsers_UserId",
                schema: "dbo",
                table: "MessageRecipient",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageRoomUser_AspNetUsers_UserId",
                schema: "dbo",
                table: "MessageRoomUser",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageUsersStatuses_AspNetUsers_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SchedulerAction_AspNetUsers_UserId",
                schema: "dbo",
                table: "SchedulerAction",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingMessage_AspNetUsers_SenderId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                column: "SenderId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingSupporter_AspNetUsers_UserId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemFunction_AspNetUsers_CreatorId",
                schema: "dbo",
                table: "SystemFunction",
                column: "CreatorId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemHelp_AspNetUsers_UserId",
                schema: "dbo",
                table: "SystemHelp",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
