using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemAttachmentUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Route",
                schema: "dbo",
                table: "SystemAttachment",
                newName: "FileName");

            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                schema: "dbo",
                table: "SystemAttachment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FileLocation",
                schema: "dbo",
                table: "SystemAttachment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsCheckout",
                schema: "dbo",
                table: "SystemAttachment",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "VersionNumber",
                schema: "dbo",
                table: "SystemAttachment",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileExtension",
                schema: "dbo",
                table: "SystemAttachment");

            migrationBuilder.DropColumn(
                name: "FileLocation",
                schema: "dbo",
                table: "SystemAttachment");

            migrationBuilder.DropColumn(
                name: "IsCheckout",
                schema: "dbo",
                table: "SystemAttachment");

            migrationBuilder.DropColumn(
                name: "VersionNumber",
                schema: "dbo",
                table: "SystemAttachment");

            migrationBuilder.RenameColumn(
                name: "FileName",
                schema: "dbo",
                table: "SystemAttachment",
                newName: "Route");
        }
    }
}
