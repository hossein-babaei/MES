using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemModel",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Path = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsSystemic = table.Column<bool>(type: "bit", nullable: false),
                    DefaultSelectedProperty = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemModel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemModelProperties",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SystemModelId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemModelProperties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemModelProperties_SystemModel_SystemModelId",
                        column: x => x.SystemModelId,
                        principalSchema: "dbo",
                        principalTable: "SystemModel",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SystemModelSearchDefaults",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SystemModelId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemModelSearchDefaults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemModelSearchDefaults_SystemModel_SystemModelId",
                        column: x => x.SystemModelId,
                        principalSchema: "dbo",
                        principalTable: "SystemModel",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemModelSearchDefaults_SystemUser_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemModel_RowId",
                schema: "dbo",
                table: "SystemModel",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModelProperties_RowId",
                schema: "dbo",
                table: "SystemModelProperties",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModelProperties_SystemModelId",
                schema: "dbo",
                table: "SystemModelProperties",
                column: "SystemModelId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModelSearchDefaults_SystemModelId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                column: "SystemModelId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModelSearchDefaults_UserId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                column: "UserId");
          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemModelProperties",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemModelSearchDefaults",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemModel",
                schema: "dbo");
        }
    }
}
