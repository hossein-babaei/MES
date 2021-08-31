using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class Scheduler : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SchedulerAction",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaseUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    QueryString = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsSystemic = table.Column<bool>(type: "bit", nullable: false),
                    ActionType = table.Column<byte>(type: "tinyint", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchedulerAction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchedulerAction_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SchedulerPlan",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Frequency = table.Column<byte>(type: "tinyint", nullable: false),
                    RecursEvery = table.Column<int>(type: "int", nullable: false),
                    OneTimeOccurrenceTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Weekdays = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DayOfMonth = table.Column<int>(type: "int", nullable: false),
                    DailyFrequenceType = table.Column<byte>(type: "tinyint", nullable: false),
                    DailyOnceTime = table.Column<int>(type: "int", nullable: false),
                    DailyEveryTime = table.Column<int>(type: "int", nullable: false),
                    DailyEveryType = table.Column<byte>(type: "tinyint", nullable: false),
                    DailyEveryStartingAtTime = table.Column<int>(type: "int", nullable: false),
                    DailyEveryEndingAtTime = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchedulerPlan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SchedulerActionPlan",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastRun = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SchedulerActionId = table.Column<long>(type: "bigint", nullable: false),
                    SchedulerPlanId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchedulerActionPlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchedulerActionPlan_SchedulerAction_SchedulerActionId",
                        column: x => x.SchedulerActionId,
                        principalSchema: "dbo",
                        principalTable: "SchedulerAction",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SchedulerActionPlan_SchedulerPlan_SchedulerPlanId",
                        column: x => x.SchedulerPlanId,
                        principalSchema: "dbo",
                        principalTable: "SchedulerPlan",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerAction_RowId",
                schema: "dbo",
                table: "SchedulerAction",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerAction_UserId",
                schema: "dbo",
                table: "SchedulerAction",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerActionPlan_RowId",
                schema: "dbo",
                table: "SchedulerActionPlan",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerActionPlan_SchedulerActionId",
                schema: "dbo",
                table: "SchedulerActionPlan",
                column: "SchedulerActionId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerActionPlan_SchedulerPlanId",
                schema: "dbo",
                table: "SchedulerActionPlan",
                column: "SchedulerPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerPlan_RowId",
                schema: "dbo",
                table: "SchedulerPlan",
                column: "RowId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SchedulerActionPlan",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SchedulerAction",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SchedulerPlan",
                schema: "dbo");
        }
    }
}
