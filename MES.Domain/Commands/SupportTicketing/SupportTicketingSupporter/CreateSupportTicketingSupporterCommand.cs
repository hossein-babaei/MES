using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter
{
    public class CreateSupportTicketingSupporterCommand : SupportTicketingSupporterCommand
    {
        public CreateSupportTicketingSupporterCommand()
        {

        }

        public CreateSupportTicketingSupporterCommand(string nickName, DateTime validFrom, DateTime? validTo, string userId)
        {
            NickName = nickName;
            ValidFrom = validFrom;
            ValidTo = validTo;
            UserId = userId;
        }
    }
}
