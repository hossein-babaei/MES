using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemSearchModelPropertyLookup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AutoCompleteStatus",
                schema: "dbo",
                table: "SystemSearchModelProperties",
                newName: "LookupStatus");

            migrationBuilder.AddColumn<bool>(
                name: "LookupDisplayValue",
                schema: "dbo",
                table: "SystemSearchModelProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LookupDisplayValue",
                schema: "dbo",
                table: "SystemSearchModelProperties");

            migrationBuilder.RenameColumn(
                name: "LookupStatus",
                schema: "dbo",
                table: "SystemSearchModelProperties",
                newName: "AutoCompleteStatus");
        }
    }
}
