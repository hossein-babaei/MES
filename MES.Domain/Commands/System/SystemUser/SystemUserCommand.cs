using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.System.SystemUser
{
    public class SystemUserCommand : Command
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Avatar { get; set; }
        public string AccessibleFromIpAddesses { get; set; }
        public string AccessibleFromPcNames { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
