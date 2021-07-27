using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class NavigationMap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemHelps_AspNetUsers_UserId",
                schema: "dbo",
                table: "SystemHelps");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemHelps_SystemTranslate_SystemTranslateId",
                schema: "dbo",
                table: "SystemHelps");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemTranslate_SystemLanguage_LanguageId",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemModules",
                schema: "dbo",
                table: "SystemModules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemHelps",
                schema: "dbo",
                table: "SystemHelps");

            migrationBuilder.RenameTable(
                name: "SystemModules",
                schema: "dbo",
                newName: "SystemModule",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "SystemHelps",
                schema: "dbo",
                newName: "SystemHelp",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_SystemHelps_UserId",
                schema: "dbo",
                table: "SystemHelp",
                newName: "IX_SystemHelp_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SystemHelps_SystemTranslateId",
                schema: "dbo",
                table: "SystemHelp",
                newName: "IX_SystemHelp_SystemTranslateId");

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemic",
                schema: "dbo",
                table: "SystemLanguage",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemModule",
                schema: "dbo",
                table: "SystemModule",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemHelp",
                schema: "dbo",
                table: "SystemHelp",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "NavigationMapType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    IsSystemic = table.Column<bool>(type: "bit", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NavigationMapType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSubModule",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModuleId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSubModule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSubModule_SystemModule_ModuleId",
                        column: x => x.ModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemModule",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SystemFunction",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TableId = table.Column<long>(type: "bigint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Predecessor = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    SubModuleId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemFunction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemFunction_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemFunction_SystemSubModule_SubModuleId",
                        column: x => x.SubModuleId,
                        principalSchema: "dbo",
                        principalTable: "SystemSubModule",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NavigationMap",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    TypeId = table.Column<long>(type: "bigint", nullable: false),
                    FunctionId = table.Column<long>(type: "bigint", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NavigationMap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NavigationMap_NavigationMapType_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "dbo",
                        principalTable: "NavigationMapType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NavigationMap_SystemFunction_FunctionId",
                        column: x => x.FunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "NavigationMapType",
                columns: new[] { "Id", "IsSystemic", "RowId", "Title" },
                values: new object[] { 1L, true, "52337fa0-131a-4030-a523-1059504cf859", "Default" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "IsSystemic", "RowId" },
                values: new object[] { true, "2b8150b2-25c3-40d8-824e-b558271b036d" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "SystemLanguage",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "IsSystemic", "RowId" },
                values: new object[] { true, "714c8270-d8fb-42f4-ba08-f0700381bb6b" });

            migrationBuilder.CreateIndex(
                name: "IX_SystemTranslate_RowId",
                schema: "dbo",
                table: "SystemTranslate",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemLanguage_RowId",
                schema: "dbo",
                table: "SystemLanguage",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModule_RowId",
                schema: "dbo",
                table: "SystemModule",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemHelp_RowId",
                schema: "dbo",
                table: "SystemHelp",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMap_FunctionId",
                schema: "dbo",
                table: "NavigationMap",
                column: "FunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMap_RowId",
                schema: "dbo",
                table: "NavigationMap",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMap_TypeId",
                schema: "dbo",
                table: "NavigationMap",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMapType_RowId",
                schema: "dbo",
                table: "NavigationMapType",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_CreatorId",
                schema: "dbo",
                table: "SystemFunction",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_RowId",
                schema: "dbo",
                table: "SystemFunction",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_SubModuleId",
                schema: "dbo",
                table: "SystemFunction",
                column: "SubModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSubModule_ModuleId",
                schema: "dbo",
                table: "SystemSubModule",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSubModule_RowId",
                schema: "dbo",
                table: "SystemSubModule",
                column: "RowId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemHelp_AspNetUsers_UserId",
                schema: "dbo",
                table: "SystemHelp",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemHelp_SystemTranslate_SystemTranslateId",
                schema: "dbo",
                table: "SystemHelp",
                column: "SystemTranslateId",
                principalSchema: "dbo",
                principalTable: "SystemTranslate",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemTranslate_SystemLanguage_LanguageId",
                schema: "dbo",
                table: "SystemTranslate",
                column: "LanguageId",
                principalSchema: "dbo",
                principalTable: "SystemLanguage",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemHelp_AspNetUsers_UserId",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemHelp_SystemTranslate_SystemTranslateId",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemTranslate_SystemLanguage_LanguageId",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropTable(
                name: "NavigationMap",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "NavigationMapType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemFunction",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemSubModule",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_SystemTranslate_RowId",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropIndex(
                name: "IX_SystemLanguage_RowId",
                schema: "dbo",
                table: "SystemLanguage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemModule",
                schema: "dbo",
                table: "SystemModule");

            migrationBuilder.DropIndex(
                name: "IX_SystemModule_RowId",
                schema: "dbo",
                table: "SystemModule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemHelp",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropIndex(
                name: "IX_SystemHelp_RowId",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropColumn(
                name: "IsSystemic",
                schema: "dbo",
                table: "SystemLanguage");

            migrationBuilder.RenameTable(
                name: "SystemModule",
                schema: "dbo",
                newName: "SystemModules",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "SystemHelp",
                schema: "dbo",
                newName: "SystemHelps",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_SystemHelp_UserId",
                schema: "dbo",
                table: "SystemHelps",
                newName: "IX_SystemHelps_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SystemHelp_SystemTranslateId",
                schema: "dbo",
                table: "SystemHelps",
                newName: "IX_SystemHelps_SystemTranslateId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemModules",
                schema: "dbo",
                table: "SystemModules",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemHelps",
                schema: "dbo",
                table: "SystemHelps",
                column: "Id");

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

            migrationBuilder.AddForeignKey(
                name: "FK_SystemHelps_AspNetUsers_UserId",
                schema: "dbo",
                table: "SystemHelps",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemHelps_SystemTranslate_SystemTranslateId",
                schema: "dbo",
                table: "SystemHelps",
                column: "SystemTranslateId",
                principalSchema: "dbo",
                principalTable: "SystemTranslate",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemTranslate_SystemLanguage_LanguageId",
                schema: "dbo",
                table: "SystemTranslate",
                column: "LanguageId",
                principalSchema: "dbo",
                principalTable: "SystemLanguage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
