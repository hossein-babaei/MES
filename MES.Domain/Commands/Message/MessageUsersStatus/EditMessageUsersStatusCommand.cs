using System;

namespace MES.Domain.Commands.Message.MessageUsersStatus
{
    public class EditMessageUsersStatusCommand : MessageUsersStatusCommand
    {
        public EditMessageUsersStatusCommand()
        {

        }

        public EditMessageUsersStatusCommand(long id, bool isOnline, DateTime lastSeen, string connectionId, string userId)
        {
            Id = id;
            IsOnline = isOnline;
            LastSeen = lastSeen;
            ConnectionId = connectionId;
            UserId = userId;
        }
    }
}
