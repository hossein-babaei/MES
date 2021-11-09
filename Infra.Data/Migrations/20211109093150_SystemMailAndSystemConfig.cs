using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemMailAndSystemConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemConfig",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MailSmtpDomain = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    MailSmtpPort = table.Column<int>(type: "int", nullable: false),
                    MailAddress = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    MailUsername = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    MailPassword = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    MailDisplayName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    MailSsl = table.Column<bool>(type: "bit", nullable: false),
                    LanguageId = table.Column<long>(type: "bigint", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemConfig", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemConfig_SystemLanguage_LanguageId",
                        column: x => x.LanguageId,
                        principalSchema: "dbo",
                        principalTable: "SystemLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemMail",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Subject = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    MailContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SendDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Attachment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Route = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SenderUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemMail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemMail_SystemUser_SenderUserId",
                        column: x => x.SenderUserId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SystemMailReceiver",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    SystemMailId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemMailReceiver", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemMailReceiver_SystemMail_SystemMailId",
                        column: x => x.SystemMailId,
                        principalSchema: "dbo",
                        principalTable: "SystemMail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemConfig_LanguageId",
                schema: "dbo",
                table: "SystemConfig",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemConfig_RowId",
                schema: "dbo",
                table: "SystemConfig",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemMail_RowId",
                schema: "dbo",
                table: "SystemMail",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemMail_SenderUserId",
                schema: "dbo",
                table: "SystemMail",
                column: "SenderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemMailReceiver_RowId",
                schema: "dbo",
                table: "SystemMailReceiver",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemMailReceiver_SystemMailId",
                schema: "dbo",
                table: "SystemMailReceiver",
                column: "SystemMailId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemConfig",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemMailReceiver",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemMail",
                schema: "dbo");
        }
    }
}
