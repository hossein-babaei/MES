using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SupportTicketingTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SupportTicketingSupporter",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NickName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportTicketingSupporter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportTicketingSupporter_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketingType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportTicketingType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketingSupporterAccess",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SupporterId = table.Column<long>(type: "bigint", nullable: false),
                    SupportTicketingSupporterId = table.Column<long>(type: "bigint", nullable: true),
                    SubModuleId = table.Column<long>(type: "bigint", nullable: false),
                    FunctionId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportTicketingSupporterAccess", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportTicketingSupporterAccess_SupportTicketingSupporter_SupportTicketingSupporterId",
                        column: x => x.SupportTicketingSupporterId,
                        principalSchema: "dbo",
                        principalTable: "SupportTicketingSupporter",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupportTicketingSupporterAccess_SystemFunction_FunctionId",
                        column: x => x.FunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupportTicketingSupporterAccess_SystemSubModule_SubModuleId",
                        column: x => x.SubModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemSubModule",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketingRoom",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    SupporterUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TicketCode = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    SupportTicketingTypeId = table.Column<long>(type: "bigint", nullable: false),
                    SubModuleId = table.Column<long>(type: "bigint", nullable: false),
                    SystemSubModuleId = table.Column<long>(type: "bigint", nullable: true),
                    FunctionId = table.Column<long>(type: "bigint", nullable: false),
                    SystemFunctionId = table.Column<long>(type: "bigint", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportTicketingRoom", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportTicketingRoom_SupportTicketingType_SupportTicketingTypeId",
                        column: x => x.SupportTicketingTypeId,
                        principalSchema: "dbo",
                        principalTable: "SupportTicketingType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupportTicketingRoom_SystemFunction_SystemFunctionId",
                        column: x => x.SystemFunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupportTicketingRoom_SystemSubModule_SystemSubModuleId",
                        column: x => x.SystemSubModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemSubModule",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketingMessage",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Attachment = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    SupportTicketingRoomId = table.Column<long>(type: "bigint", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportTicketingMessage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportTicketingMessage_AspNetUsers_SenderId",
                        column: x => x.SenderId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupportTicketingMessage_SupportTicketingRoom_SupportTicketingRoomId",
                        column: x => x.SupportTicketingRoomId,
                        principalSchema: "dbo",
                        principalTable: "SupportTicketingRoom",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingMessage_RowId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingMessage_SenderId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingMessage_SupportTicketingRoomId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                column: "SupportTicketingRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_RowId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_SupportTicketingTypeId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SupportTicketingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_SystemFunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_SystemSubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SystemSubModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_TicketCode",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "TicketCode");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporter_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporter_UserId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_FunctionId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "FunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_SubModuleId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "SubModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_SupportTicketingSupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "SupportTicketingSupporterId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingType_RowId",
                schema: "dbo",
                table: "SupportTicketingType",
                column: "RowId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupportTicketingMessage",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SupportTicketingSupporterAccess",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SupportTicketingRoom",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SupportTicketingSupporter",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SupportTicketingType",
                schema: "dbo");
        }
    }
}
