using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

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

    public class SystemUserListSearchModel
    {

        [Display(Name = "SystemUserListSearchModel**UserName")]
        public string UserName { get; set; }

        [Display(Name = "SystemUserListSearchModel**Email")]
        public string Email { get; set; }

        [Display(Name = "SystemUserListSearchModel**PhoneNumber")]
        public string PhoneNumber { get; set; }

        [Display(Name = "SystemUserListSearchModel**Firstname")]
        public string Firstname { get; set; }

        [Display(Name = "SystemUserListSearchModel**Lastname")]
        public string Lastname { get; set; }

        [Display(Name = "SystemUserListSearchModel**HasRole")]
        public bool HasRole { get; set; }

        [Display(Name = "SystemUserListSearchModel**RegisterDate")]
        public DateTime RegisterDate { get; set; }
    }
}
