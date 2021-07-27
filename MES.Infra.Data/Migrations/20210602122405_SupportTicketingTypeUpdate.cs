using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SupportTicketingTypeUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CloseTicketAfterHours",
                schema: "dbo",
                table: "SupportTicketingType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DefaultMessage",
                schema: "dbo",
                table: "SupportTicketingType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CloseTicketAfterHours",
                schema: "dbo",
                table: "SupportTicketingType");

            migrationBuilder.DropColumn(
                name: "DefaultMessage",
                schema: "dbo",
                table: "SupportTicketingType");
        }
    }
}
