using System;

namespace MES.Domain.Commands.Message.MessageUsersStatus
{
    public class CreateMessageUsersStatusCommand : MessageUsersStatusCommand
    {
        public CreateMessageUsersStatusCommand()
        {

        }

        public CreateMessageUsersStatusCommand(bool isOnline, DateTime lastSeen, string connectionId, string userId)
        {
            IsOnline = isOnline;
            LastSeen = lastSeen;
            ConnectionId = connectionId;
            UserId = userId;
        }
    }
}
