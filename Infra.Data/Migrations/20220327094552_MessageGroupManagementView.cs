using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class MessageGroupManagementView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    Create View MessageGroupManagementView
    AS
    SELECT        dbo.MessageGroup.Id, dbo.MessageGroup.ValidFrom, dbo.MessageGroup.ValidTo, dbo.MessageGroup.Title, dbo.MessageGroup.RowId, dbo.MessageGroup.Avatar, dbo.SystemUser.Firstname + ' ' + dbo.SystemUser.Lastname AS OwnerName
    FROM            dbo.MessageGroup INNER JOIN
                         dbo.SystemUser ON dbo.MessageGroup.OwnerUserId = dbo.SystemUser.Id
    WHERE        (dbo.MessageGroup.Type = 0)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View MessageGroupManagementView");
        }
    }
}
