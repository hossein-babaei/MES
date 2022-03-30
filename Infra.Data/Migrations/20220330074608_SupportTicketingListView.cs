using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SupportTicketingListView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create View SupportTicketingListView
    AS
    SELECT        dbo.SupportTicketingRoom.UpdatedAt, dbo.SystemFunction.Name AS FunctionName, dbo.SupportTicketingRoom.RowId, dbo.SystemUser.Firstname, dbo.SystemUser.Lastname, dbo.SupportTicketingRoom.Status, 
                         dbo.SupportTicketingRoom.Subject, dbo.SystemSubModule.Name AS SubModuleName, dbo.SupportTicketingRoom.TicketCode, dbo.SupportTicketingRoom.SupportTicketingTypeId, 
                         dbo.SupportTicketingType.Title AS SupportTicketingTypeTitle, dbo.SupportTicketingRoom.Id, dbo.SupportTicketingRoom.SupporterId
FROM            dbo.SupportTicketingRoom INNER JOIN
                         dbo.SystemSubModule ON dbo.SupportTicketingRoom.SubModuleId = dbo.SystemSubModule.Id INNER JOIN
                         dbo.SystemFunction ON dbo.SystemSubModule.Id = dbo.SystemFunction.SubModuleId INNER JOIN
                         dbo.SystemUser ON dbo.SystemFunction.CreatorId = dbo.SystemUser.Id INNER JOIN
                         dbo.SupportTicketingType ON dbo.SupportTicketingRoom.SupportTicketingTypeId = dbo.SupportTicketingType.Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View SupportTicketingListView");
        }
    }
}
