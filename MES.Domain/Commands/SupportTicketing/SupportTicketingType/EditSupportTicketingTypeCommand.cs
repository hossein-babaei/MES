using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingType
{
    public class EditSupportTicketingTypeCommand : SupportTicketingTypeCommand
    {
        public EditSupportTicketingTypeCommand()
        {

        }

        public EditSupportTicketingTypeCommand(long id, string title, string defaultMessage, int closeTicketAfterHours, DateTime validFrom, DateTime? validTo)
        {
            Id = id;
            Title = title;
            DefaultMessage = defaultMessage;
            CloseTicketAfterHours = closeTicketAfterHours;
            ValidFrom = validFrom;
            ValidTo = validTo;
        }
    }
}
