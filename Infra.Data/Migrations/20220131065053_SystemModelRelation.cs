using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemModelRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemModelRelation",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceTable = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ReferenceColumn = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ParentTable = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ParentColumn = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SystemModelPropertyName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ReferenceTableId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemModelRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemModelRelation_SystemModel_ReferenceTableId",
                        column: x => x.ReferenceTableId,
                        principalSchema: "dbo",
                        principalTable: "SystemModel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemModelRelation_ReferenceTableId",
                schema: "dbo",
                table: "SystemModelRelation",
                column: "ReferenceTableId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemModelRelation",
                schema: "dbo");
        }
    }
}
