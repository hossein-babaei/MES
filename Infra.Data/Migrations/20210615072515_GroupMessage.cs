using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class GroupMessage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ValidFrom",
                schema: "dbo",
                table: "MessageRoomUser",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidTo",
                schema: "dbo",
                table: "MessageRoomUser",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "GroupId",
                schema: "dbo",
                table: "MessageRoom",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MessageGroup",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    OwnerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    MessageRoomId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageGroup_AspNetUsers_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MessageGroup_MessageRoom_MessageRoomId",
                        column: x => x.MessageRoomId,
                        principalSchema: "dbo",
                        principalTable: "MessageRoom",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MessageGroup_MessageRoomId",
                schema: "dbo",
                table: "MessageGroup",
                column: "MessageRoomId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageGroup_OwnerUserId",
                schema: "dbo",
                table: "MessageGroup",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageGroup_RowId",
                schema: "dbo",
                table: "MessageGroup",
                column: "RowId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MessageGroup",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                schema: "dbo",
                table: "MessageRoomUser");

            migrationBuilder.DropColumn(
                name: "ValidTo",
                schema: "dbo",
                table: "MessageRoomUser");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "dbo",
                table: "MessageRoom");
        }
    }
}
