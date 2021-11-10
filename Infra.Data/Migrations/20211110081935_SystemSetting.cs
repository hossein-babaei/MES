using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemSetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemCompany",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LanguageId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCompany", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemCompany_SystemLanguage_LanguageId",
                        column: x => x.LanguageId,
                        principalSchema: "dbo",
                        principalTable: "SystemLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                name: "SystemCompanyMailSetting",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MailType = table.Column<int>(type: "int", nullable: false),
                    SmtpDomain = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    SmtpPort = table.Column<int>(type: "int", nullable: false),
                    MailAddress = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Ssl = table.Column<bool>(type: "bit", nullable: false),
                    SystemCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCompanyMailSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemCompanyMailSetting_SystemCompany_SystemCompanyId",
                        column: x => x.SystemCompanyId,
                        principalSchema: "dbo",
                        principalTable: "SystemCompany",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SystemCompanySmsSetting",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProviderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SystemCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCompanySmsSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemCompanySmsSetting_SystemCompany_SystemCompanyId",
                        column: x => x.SystemCompanyId,
                        principalSchema: "dbo",
                        principalTable: "SystemCompany",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateTable(
                name: "SystemCompanySmsTemplate",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SmsTemplate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SystemCompanySmsSettingId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCompanySmsTemplate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemCompanySmsTemplate_SystemCompanySmsSetting_SystemCompanySmsSettingId",
                        column: x => x.SystemCompanySmsSettingId,
                        principalSchema: "dbo",
                        principalTable: "SystemCompanySmsSetting",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompany_LanguageId",
                schema: "dbo",
                table: "SystemCompany",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanyMailSetting_RowId",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanyMailSetting_SystemCompanyId",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                column: "SystemCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsSetting_RowId",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsSetting_SystemCompanyId",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                column: "SystemCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsTemplate_RowId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsTemplate_SystemCompanySmsSettingId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                column: "SystemCompanySmsSettingId");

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
                name: "SystemCompanyMailSetting",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemCompanySmsTemplate",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemMailReceiver",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemCompanySmsSetting",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemMail",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemCompany",
                schema: "dbo");
        }
    }
}
