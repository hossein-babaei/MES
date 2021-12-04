using MES.Application.Library.Attributes;
using System;

namespace MES.Domain.DirectCommands.System.SystemUser
{
    public class SystemUserListCommand
    {
        [IgnoreProperty]
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }

        [IgnoreProperty]
        public string Avatar { get; set; }
        public bool HasRole { get; set; }
        public DateTime RegisterDate { get; set; }

        [IgnoreProperty]
        public DateTimeOffset? LockoutEnd { get; set; }
    }
}
