using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class UserSupportTicketingListView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create View UserSupportTicketingListView
    AS
    SELECT        dbo.SupportTicketingRoom.Id, dbo.SystemFunction.Name AS FunctionName, dbo.SupportTicketingRoom.Status, dbo.SupportTicketingRoom.Subject, dbo.SystemSubModule.Name AS SubModuleName, 
                         dbo.SupportTicketingSupporter.NickName AS SupporterNickName, dbo.SupportTicketingRoom.SupportTicketingTypeId, dbo.SupportTicketingType.Title AS SupportTicketingTypeTitle, dbo.SupportTicketingRoom.TicketCode, 
                         dbo.SupportTicketingRoom.UpdatedAt, dbo.SupportTicketingRoom.StartedByUserId
FROM            dbo.SupportTicketingRoom INNER JOIN
                         dbo.SupportTicketingSupporter ON dbo.SupportTicketingRoom.SupporterId = dbo.SupportTicketingSupporter.Id INNER JOIN
                         dbo.SupportTicketingType ON dbo.SupportTicketingRoom.SupportTicketingTypeId = dbo.SupportTicketingType.Id INNER JOIN
                         dbo.SystemFunction ON dbo.SupportTicketingRoom.Id = dbo.SystemFunction.Id INNER JOIN
                         dbo.SystemSubModule ON dbo.SupportTicketingRoom.SubModuleId = dbo.SystemSubModule.Id AND dbo.SystemFunction.SubModuleId = dbo.SystemSubModule.Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View UserSupportTicketingListView");
        }
    }
}
