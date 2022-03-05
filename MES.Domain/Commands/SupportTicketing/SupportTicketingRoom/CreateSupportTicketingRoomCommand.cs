using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingRoom
{
    public class CreateSupportTicketingRoomCommand : SupportTicketingRoomCommand
    {
        public CreateSupportTicketingRoomCommand()
        {

        }

        public CreateSupportTicketingRoomCommand(DateTime createdAt, DateTime updatedAt, string ticketCode, string subject, SupportTicketingStatus status, string startedByUserId, string endedByUserId, long supporterId, long supportTicketingTypeId, long subModuleId, long functionId)
        {
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            TicketCode = ticketCode;
            Subject = subject;
            Status = status;
            StartedByUserId = startedByUserId;
            EndedByUserId = endedByUserId;
            SupporterId = supporterId;
            SupportTicketingTypeId = supportTicketingTypeId;
            SubModuleId = subModuleId;
            FunctionId = functionId;
        }
    }
}
