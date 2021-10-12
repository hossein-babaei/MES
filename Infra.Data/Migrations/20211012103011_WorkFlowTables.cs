using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class WorkFlowTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses",
                schema: "dbo");

            migrationBuilder.AddColumn<long>(
                name: "SystemModelId",
                schema: "dbo",
                table: "SystemFunction",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WorkflowInfo",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sequence = table.Column<long>(type: "bigint", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ModifierUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowInfo_SystemUser_CreatorId",
                        column: x => x.CreatorId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WorkflowInfo_SystemUser_ModifierUserId",
                        column: x => x.ModifierUserId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WorkflowMessageCategory",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowMessageCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowMessageCategory_SystemUser_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowStepData",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    PropertyValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyType = table.Column<int>(type: "int", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowStepData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowStep",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    StepSequence = table.Column<int>(type: "int", nullable: false),
                    ReturnToStepSequence = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    WorkflowInfoId = table.Column<long>(type: "bigint", nullable: false),
                    FunctionId = table.Column<long>(type: "bigint", nullable: false),
                    RouteId = table.Column<long>(type: "bigint", nullable: true),
                    PreviousStepId = table.Column<long>(type: "bigint", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowStep", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowStep_SystemFunction_FunctionId",
                        column: x => x.FunctionId,
                        principalSchema: "dbo",
                        principalTable: "SystemFunction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowStep_SystemSecurityRoutes_RouteId",
                        column: x => x.RouteId,
                        principalSchema: "dbo",
                        principalTable: "SystemSecurityRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowStep_SystemUser_CreatorId",
                        column: x => x.CreatorId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowStep_WorkflowInfo_WorkflowInfoId",
                        column: x => x.WorkflowInfoId,
                        principalSchema: "dbo",
                        principalTable: "WorkflowInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowStep_WorkflowStep_PreviousStepId",
                        column: x => x.PreviousStepId,
                        principalSchema: "dbo",
                        principalTable: "WorkflowStep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowRecipient",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ReminderDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReadDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceiverUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CategoryId = table.Column<long>(type: "bigint", nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowRecipient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowRecipient_SystemUser_ReceiverUserId",
                        column: x => x.ReceiverUserId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowRecipient_WorkflowMessageCategory_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "dbo",
                        principalTable: "WorkflowMessageCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowMessage",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDone = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    RelatedMessageId = table.Column<long>(type: "bigint", nullable: true),
                    WorkflowStepId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowMessage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowMessage_WorkflowMessage_RelatedMessageId",
                        column: x => x.RelatedMessageId,
                        principalSchema: "dbo",
                        principalTable: "WorkflowMessage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowMessage_WorkflowStep_WorkflowStepId",
                        column: x => x.WorkflowStepId,
                        principalSchema: "dbo",
                        principalTable: "WorkflowStep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_SystemModelId",
                schema: "dbo",
                table: "SystemFunction",
                column: "SystemModelId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInfo_CreatorId",
                schema: "dbo",
                table: "WorkflowInfo",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInfo_ModifierUserId",
                schema: "dbo",
                table: "WorkflowInfo",
                column: "ModifierUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInfo_RowId",
                schema: "dbo",
                table: "WorkflowInfo",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessage_RelatedMessageId",
                schema: "dbo",
                table: "WorkflowMessage",
                column: "RelatedMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessage_RowId",
                schema: "dbo",
                table: "WorkflowMessage",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessage_WorkflowStepId",
                schema: "dbo",
                table: "WorkflowMessage",
                column: "WorkflowStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessageCategory_RowId",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessageCategory_UserId",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRecipient_CategoryId",
                schema: "dbo",
                table: "WorkflowRecipient",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRecipient_ReceiverUserId",
                schema: "dbo",
                table: "WorkflowRecipient",
                column: "ReceiverUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRecipient_RowId",
                schema: "dbo",
                table: "WorkflowRecipient",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_CreatorId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_FunctionId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "FunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_PreviousStepId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "PreviousStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_RouteId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_RowId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_WorkflowInfoId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "WorkflowInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStepData_RowId",
                schema: "dbo",
                table: "WorkflowStepData",
                column: "RowId");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemFunction_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropTable(
                name: "WorkflowMessage",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WorkflowRecipient",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WorkflowStepData",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WorkflowStep",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WorkflowMessageCategory",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WorkflowInfo",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_SystemFunction_SystemModelId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropColumn(
                name: "SystemModelId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.CreateTable(
                name: "Courses",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });
        }
    }
}
