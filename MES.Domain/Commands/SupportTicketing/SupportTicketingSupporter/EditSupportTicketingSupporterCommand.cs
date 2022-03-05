using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter
{
    public class EditSupportTicketingSupporterCommand : SupportTicketingSupporterCommand
    {
        public EditSupportTicketingSupporterCommand()
        {

        }

        public EditSupportTicketingSupporterCommand(long id, string nickName, DateTime validFrom, DateTime? validTo, string userId)
        {
            Id = id;
            NickName = nickName;
            ValidFrom = validFrom;
            ValidTo = validTo;
            UserId = userId;
        }
    }
}
