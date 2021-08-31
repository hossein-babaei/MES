using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemEnum : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemEnum",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemEnum", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemEnumValues",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumValName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    EnumValValue = table.Column<int>(type: "int", nullable: false),
                    EnumId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemEnumValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemEnumValues_SystemEnum_EnumId",
                        column: x => x.EnumId,
                        principalSchema: "dbo",
                        principalTable: "SystemEnum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnum_RowId",
                schema: "dbo",
                table: "SystemEnum",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnumValues_EnumId",
                schema: "dbo",
                table: "SystemEnumValues",
                column: "EnumId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnumValues_RowId",
                schema: "dbo",
                table: "SystemEnumValues",
                column: "RowId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemEnumValues",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemEnum",
                schema: "dbo");
        }
    }
}
