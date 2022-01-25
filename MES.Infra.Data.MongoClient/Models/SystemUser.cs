using System;

namespace MES.Infra.Data.MongoClient.Models
{
    public class SystemUser
    {
        public DateTimeOffset? LockoutEnd { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public string ConcurrencyStamp { get; set; }
        public string SecurityStamp { get; set; }
        public string PasswordHash { get; set; }
        public bool EmailConfirmed { get; set; }
        public string NormalizedEmail { get; set; }
        public string Email { get; set; }
        public string NormalizedUserName { get; set; }
        public string UserName { get; set; }
        public string Id { get; set; }
        public bool LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public DateTime RegisterDate { get; set; }
        public string LockoutReason { get; set; }
        public string Avatar { get; set; }
        public string ApiAccessKey { get; set; }
        public DateTime? ApiAccessKeyGenerateTime { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string AccessibleFromPcNames { get; set; }
        public string AccessibleFromIpAddesses { get; set; }
        public string WindowsUser { get; set; }
    }
}
