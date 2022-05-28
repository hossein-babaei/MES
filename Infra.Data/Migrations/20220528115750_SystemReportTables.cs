using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemReportTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemReportListParameter",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ListValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemReportListParameter", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemReportQueryData",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    QueryString = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemReportQueryData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemReportParameter",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ParameterType = table.Column<int>(type: "int", nullable: false),
                    SystemReportListParameterId = table.Column<long>(type: "bigint", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemReportParameter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemReportParameter_SystemReportListParameter_SystemReportListParameterId",
                        column: x => x.SystemReportListParameterId,
                        principalSchema: "dbo",
                        principalTable: "SystemReportListParameter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemReport",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ReportType = table.Column<int>(type: "int", nullable: false),
                    ReportDataType = table.Column<int>(type: "int", nullable: false),
                    SystemReportConnectionId = table.Column<long>(type: "bigint", nullable: false),
                    SystemReportQueryDataId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemReport", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemReport_SystemReportConnection_SystemReportConnectionId",
                        column: x => x.SystemReportConnectionId,
                        principalSchema: "dbo",
                        principalTable: "SystemReportConnection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SystemReport_SystemReportQueryData_SystemReportQueryDataId",
                        column: x => x.SystemReportQueryDataId,
                        principalSchema: "dbo",
                        principalTable: "SystemReportQueryData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SystemReportDataParameter",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SystemReportId = table.Column<long>(type: "bigint", nullable: false),
                    SystemReportParameterId = table.Column<long>(type: "bigint", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemReportDataParameter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemReportDataParameter_SystemReport_SystemReportId",
                        column: x => x.SystemReportId,
                        principalSchema: "dbo",
                        principalTable: "SystemReport",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SystemReportDataParameter_SystemReportParameter_SystemReportParameterId",
                        column: x => x.SystemReportParameterId,
                        principalSchema: "dbo",
                        principalTable: "SystemReportParameter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemReport_SystemReportConnectionId",
                schema: "dbo",
                table: "SystemReport",
                column: "SystemReportConnectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemReport_SystemReportQueryDataId",
                schema: "dbo",
                table: "SystemReport",
                column: "SystemReportQueryDataId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportDataParameter_SystemReportId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                column: "SystemReportId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportDataParameter_SystemReportParameterId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                column: "SystemReportParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportParameter_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter",
                column: "SystemReportListParameterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemReportDataParameter",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemReport",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemReportParameter",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemReportQueryData",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SystemReportListParameter",
                schema: "dbo");
        }
    }
}
