using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemSearchModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SearchVisibility",
                schema: "dbo",
                table: "SystemModelProperties");

            migrationBuilder.CreateTable(
                name: "SystemSearchModel",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Path = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Namespace = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    DefaultSelectedProperty = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SearchPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AutoCompletePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSearchModel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSearchModelProperties",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    RelationType = table.Column<int>(type: "int", nullable: false),
                    AutoCompleteStatus = table.Column<bool>(type: "bit", nullable: false),
                    SystemSearchModelId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSearchModelProperties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSearchModelProperties_SystemSearchModel_SystemSearchModelId",
                        column: x => x.SystemSearchModelId,
                        principalSchema: "dbo",
                        principalTable: "SystemSearchModel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemSearchModel_RowId",
                schema: "dbo",
                table: "SystemSearchModel",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSearchModelProperties_RowId",
                schema: "dbo",
                table: "SystemSearchModelProperties",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSearchModelProperties_SystemSearchModelId",
                schema: "dbo",
                table: "SystemSearchModelProperties",
                column: "SystemSearchModelId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemSearchModelProperties",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemSearchModel",
                schema: "dbo");

            migrationBuilder.AddColumn<bool>(
                name: "SearchVisibility",
                schema: "dbo",
                table: "SystemModelProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
