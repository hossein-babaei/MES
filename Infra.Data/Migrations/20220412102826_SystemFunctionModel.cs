using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemFunctionModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemFunction_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropIndex(
                name: "IX_SystemFunction_SystemModelId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropColumn(
                name: "SystemModelId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.CreateTable(
                name: "SystemFunctionModel",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SystemModelId = table.Column<long>(type: "bigint", nullable: false),
                    SystemFunctionId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemFunctionModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemFunctionModel_SystemFunction_SystemFunctionId",
                        column: x => x.SystemFunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SystemFunctionModel_SystemModel_SystemModelId",
                        column: x => x.SystemModelId,
                        principalSchema: "dbo",
                        principalTable: "SystemModel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunctionModel_SystemFunctionId",
                schema: "dbo",
                table: "SystemFunctionModel",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunctionModel_SystemModelId",
                schema: "dbo",
                table: "SystemFunctionModel",
                column: "SystemModelId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemFunctionModel",
                schema: "dbo");

            migrationBuilder.AddColumn<long>(
                name: "SystemModelId",
                schema: "dbo",
                table: "SystemFunction",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_SystemModelId",
                schema: "dbo",
                table: "SystemFunction",
                column: "SystemModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemFunction_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemFunction",
                column: "SystemModelId",
                principalSchema: "dbo",
                principalTable: "SystemModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
