using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingType
{
    public class CreateSupportTicketingTypeCommand : SupportTicketingTypeCommand
    {
        public CreateSupportTicketingTypeCommand()
        {

        }

        public CreateSupportTicketingTypeCommand(string title, string defaultMessage, int closeTicketAfterHours, DateTime validFrom, DateTime? validTo)
        {
            Title = title;
            DefaultMessage = defaultMessage;
            CloseTicketAfterHours = closeTicketAfterHours;
            ValidFrom = validFrom;
            ValidTo = validTo;
        }
    }
}
