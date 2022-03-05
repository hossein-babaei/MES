using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess
{
    public class EditSupportTicketingSupporterAccessCommand : SupportTicketingSupporterAccessCommand
    {
        public EditSupportTicketingSupporterAccessCommand()
        {

        }

        public EditSupportTicketingSupporterAccessCommand(long id, DateTime validFrom, DateTime? validTo, long supporterId, long subModuleId, long functionId)
        {
            Id = id;
            ValidFrom = validFrom;
            ValidTo = validTo;
            SupporterId = supporterId;
            SubModuleId = subModuleId;
            FunctionId = functionId;
        }
    }
}
