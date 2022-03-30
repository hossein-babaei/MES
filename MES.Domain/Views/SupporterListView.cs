using System;

namespace MES.Domain.Views
{
    public class SupporterListView
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string UserId { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }

//    Create View SupporterListView
//    AS
//    SELECT dbo.SupportTicketingSupporter.Id, dbo.SupportTicketingSupporter.RowId, dbo.SystemUser.Firstname, dbo.SystemUser.Lastname, dbo.SupportTicketingSupporter.UserId, dbo.SupportTicketingSupporter.NickName,
//                         dbo.SupportTicketingSupporter.ValidFrom, dbo.SupportTicketingSupporter.ValidTo
//FROM            dbo.SupportTicketingSupporter INNER JOIN
//                         dbo.SystemUser ON dbo.SupportTicketingSupporter.UserId = dbo.SystemUser.Id
}
