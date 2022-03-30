using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SupporterListView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create View SupporterListView
    AS
    SELECT        dbo.SupportTicketingSupporter.Id, dbo.SupportTicketingSupporter.RowId, dbo.SystemUser.Firstname, dbo.SystemUser.Lastname, dbo.SupportTicketingSupporter.UserId, dbo.SupportTicketingSupporter.NickName, 
                         dbo.SupportTicketingSupporter.ValidFrom, dbo.SupportTicketingSupporter.ValidTo
FROM            dbo.SupportTicketingSupporter INNER JOIN
                         dbo.SystemUser ON dbo.SupportTicketingSupporter.UserId = dbo.SystemUser.Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View SupporterListView");
        }
    }
}
