using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ReportListParameterDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameter_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter");

            migrationBuilder.DropColumn(
                name: "ListKey",
                schema: "dbo",
                table: "SystemReportListParameter");

            migrationBuilder.DropColumn(
                name: "ListValue",
                schema: "dbo",
                table: "SystemReportListParameter");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                schema: "dbo",
                table: "SystemReportListParameter",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "SystemicValueVisibility",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "SystemReportDataParameterSystemicValue",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ValueTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ValueType = table.Column<int>(type: "int", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemReportDataParameterSystemicValue", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemReportListParameterDetail",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ListValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReportListParameterId = table.Column<long>(type: "bigint", nullable: false),
                    SystemReportListParameterId = table.Column<long>(type: "bigint", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemReportListParameterDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemReportListParameterDetail_SystemReportListParameter_SystemReportListParameterId",
                        column: x => x.SystemReportListParameterId,
                        principalSchema: "dbo",
                        principalTable: "SystemReportListParameter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportDataParameter_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                column: "SystemicValueId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportListParameterDetail_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail",
                column: "SystemReportListParameterId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportDataParameter_SystemReportDataParameterSystemicValue_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                column: "SystemicValueId",
                principalSchema: "dbo",
                principalTable: "SystemReportDataParameterSystemicValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameterDetail_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter",
                column: "SystemReportListParameterId",
                principalSchema: "dbo",
                principalTable: "SystemReportListParameterDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportDataParameter_SystemReportDataParameterSystemicValue_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameterDetail_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter");

            migrationBuilder.DropTable(
                name: "SystemReportDataParameterSystemicValue",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemReportListParameterDetail",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_SystemReportDataParameter_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.DropColumn(
                name: "Title",
                schema: "dbo",
                table: "SystemReportListParameter");

            migrationBuilder.DropColumn(
                name: "SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.DropColumn(
                name: "SystemicValueVisibility",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.AddColumn<string>(
                name: "ListKey",
                schema: "dbo",
                table: "SystemReportListParameter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ListValue",
                schema: "dbo",
                table: "SystemReportListParameter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameter_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter",
                column: "SystemReportListParameterId",
                principalSchema: "dbo",
                principalTable: "SystemReportListParameter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
