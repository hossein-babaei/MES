using System;

namespace MES.Domain.Views
{
    public class MessageGroupManagementView
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Title { get; set; }
        public string Avatar { get; set; }
        public string OwnerName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }

    //@"
    //Create View MessageGroupManagementView
    //AS
    //SELECT dbo.MessageGroup.Id, dbo.MessageGroup.ValidFrom, dbo.MessageGroup.ValidTo, dbo.MessageGroup.Title, dbo.MessageGroup.RowId, dbo.MessageGroup.Avatar, dbo.SystemUser.Firstname + ' ' + dbo.SystemUser.Lastname AS OwnerName
    //FROM            dbo.MessageGroup INNER JOIN
    //                     dbo.SystemUser ON dbo.MessageGroup.OwnerUserId = dbo.SystemUser.Id
    //WHERE        (dbo.MessageGroup.Type = 0)"
}
