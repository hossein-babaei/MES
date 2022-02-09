using Microsoft.AspNetCore.Identity;
using System;

namespace MES.Application.SearchModels
{
    public class ApplicationUserSearchModel : IdentityUser
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public DateTime RegisterDate { get; set; } = DateTime.Now;
        public string LockoutReason { get; set; }
        public string Avatar { get; set; }
        public string ApiAccessKey { get; set; }
        public DateTime? ApiAccessKeyGenerateTime { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }
        public string AccessibleFromPcNames { get; set; }
        public string AccessibleFromIpAddesses { get; set; }
        public string WindowsUser { get; set; }
    }
}
