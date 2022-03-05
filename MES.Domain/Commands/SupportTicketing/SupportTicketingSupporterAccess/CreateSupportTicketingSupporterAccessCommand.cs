using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess
{
    public class CreateSupportTicketingSupporterAccessCommand : SupportTicketingSupporterAccessCommand
    {
        public CreateSupportTicketingSupporterAccessCommand()
        {

        }

        public CreateSupportTicketingSupporterAccessCommand(DateTime validFrom, DateTime? validTo, long supporterId, long subModuleId, long functionId)
        {
            ValidFrom = validFrom;
            ValidTo = validTo;
            SupporterId = supporterId;
            SubModuleId = subModuleId;
            FunctionId = functionId;
        }
    }
}
