using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class MessageTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoginSlider",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_MessageUsersStatuses_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.AddColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageUsersStatuses",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MessageRoom",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageRoom", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemLoginSlider",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemLoginSlider", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemLoginSlider_SystemLanguage_LanguageId",
                        column: x => x.LanguageId,
                        principalSchema: "dbo",
                        principalTable: "SystemLanguage",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Message",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MessageContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MessageRoomId = table.Column<long>(type: "bigint", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Message", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Message_AspNetUsers_SenderId",
                        column: x => x.SenderId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Message_MessageRoom_MessageRoomId",
                        column: x => x.MessageRoomId,
                        principalSchema: "dbo",
                        principalTable: "MessageRoom",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MessageRoomUser",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageRoomId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageRoomUser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageRoomUser_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MessageRoomUser_MessageRoom_MessageRoomId",
                        column: x => x.MessageRoomId,
                        principalSchema: "dbo",
                        principalTable: "MessageRoom",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MessageRecipient",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ReadDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MessageId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageRecipient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageRecipient_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MessageRecipient_Message_MessageId",
                        column: x => x.MessageId,
                        principalSchema: "dbo",
                        principalTable: "Message",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MessageUsersStatuses_RowId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageUsersStatuses_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Message_MessageRoomId",
                schema: "dbo",
                table: "Message",
                column: "MessageRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_RowId",
                schema: "dbo",
                table: "Message",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_SenderId",
                schema: "dbo",
                table: "Message",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRecipient_MessageId",
                schema: "dbo",
                table: "MessageRecipient",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRecipient_RowId",
                schema: "dbo",
                table: "MessageRecipient",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRecipient_UserId",
                schema: "dbo",
                table: "MessageRecipient",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoom_RowId",
                schema: "dbo",
                table: "MessageRoom",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoomUser_MessageRoomId",
                schema: "dbo",
                table: "MessageRoomUser",
                column: "MessageRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoomUser_RowId",
                schema: "dbo",
                table: "MessageRoomUser",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoomUser_UserId",
                schema: "dbo",
                table: "MessageRoomUser",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemLoginSlider_LanguageId",
                schema: "dbo",
                table: "SystemLoginSlider",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemLoginSlider_RowId",
                schema: "dbo",
                table: "SystemLoginSlider",
                column: "RowId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MessageRecipient",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MessageRoomUser",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemLoginSlider",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Message",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MessageRoom",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_MessageUsersStatuses_RowId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropIndex(
                name: "IX_MessageUsersStatuses_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropColumn(
                name: "RowId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.CreateTable(
                name: "LoginSlider",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LanguageId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginSlider", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoginSlider_SystemLanguage_LanguageId",
                        column: x => x.LanguageId,
                        principalSchema: "dbo",
                        principalTable: "SystemLanguage",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MessageUsersStatuses_UserId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginSlider_LanguageId",
                schema: "dbo",
                table: "LoginSlider",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginSlider_RowId",
                schema: "dbo",
                table: "LoginSlider",
                column: "RowId");
        }
    }
}
