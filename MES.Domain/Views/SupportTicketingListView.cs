using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Views
{
    public class SupportTicketingListView
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string TicketCode { get; set; }
        public string Subject { get; set; }
        public SupportTicketingStatus Status { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public long SupportTicketingTypeId { get; set; }
        public string SupportTicketingTypeTitle { get; set; }
        public string SubModuleName { get; set; }
        public string FunctionName { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long SupporterId { get; set; }
    }

//    Create View SupportTicketingListView
//    AS
//    SELECT dbo.SupportTicketingRoom.UpdatedAt, dbo.SystemFunction.Name AS FunctionName, dbo.SupportTicketingRoom.RowId, dbo.SystemUser.Firstname, dbo.SystemUser.Lastname, dbo.SupportTicketingRoom.Status,
//                        dbo.SupportTicketingRoom.Subject, dbo.SystemSubModule.Name AS SubModuleName, dbo.SupportTicketingRoom.TicketCode, dbo.SupportTicketingRoom.SupportTicketingTypeId,
//                        dbo.SupportTicketingType.Title AS SupportTicketingTypeTitle, dbo.SupportTicketingRoom.Id, dbo.SupportTicketingRoom.SupporterId
//FROM            dbo.SupportTicketingRoom INNER JOIN
//                        dbo.SystemSubModule ON dbo.SupportTicketingRoom.SubModuleId = dbo.SystemSubModule.Id INNER JOIN

//                        dbo.SystemFunction ON dbo.SystemSubModule.Id = dbo.SystemFunction.SubModuleId INNER JOIN

//                        dbo.SystemUser ON dbo.SystemFunction.CreatorId = dbo.SystemUser.Id INNER JOIN

//                        dbo.SupportTicketingType ON dbo.SupportTicketingRoom.SupportTicketingTypeId = dbo.SupportTicketingType.Id
}
