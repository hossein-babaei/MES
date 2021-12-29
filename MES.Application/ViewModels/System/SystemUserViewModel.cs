using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemUserViewModel
    {
        public string Id { get; set; }
        public string Password { get; set; }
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

    public class SystemUserListViewModel
    {
        public string Id { get; set; }

        [Display(Name = "SystemUserListViewModel**UserName")]
        public string UserName { get; set; }

        [Display(Name = "SystemUserListViewModel**Email")]
        public string Email { get; set; }

        [Display(Name = "SystemUserListViewModel**PhoneNumber")]
        public string PhoneNumber { get; set; }

        [Display(Name = "SystemUserListViewModel**Firstname")]
        public string Firstname { get; set; }

        [Display(Name = "SystemUserListViewModel**Lastname")]
        public string Lastname { get; set; }

        [Display(Name = "SystemUserListViewModel**Avatar")]
        public string Avatar { get; set; }

        [Display(Name = "SystemUserListViewModel**HasRole")]
        public bool HasRole { get; set; }

        [Display(Name = "SystemUserListViewModel**RegisterDate")]
        public DateTime RegisterDate { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
    }

    public class SystemUserRolesViewModel
    {
        public string Id { get; set; }

        [Display(Name = "SystemUserRolesViewModel**Name")]
        public string Name { get; set; }
    }

    public class CreateUserViewModel
    {
        [Display(Name = "CreateUserViewModel**RoleName")]
        public string[] RoleName { get; set; }

        [Display(Name = "CreateUserViewModel**UserName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string UserName { get; set; }

        [Display(Name = "CreateUserViewModel**Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(128, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }

        [Display(Name = "CreateUserViewModel**PhoneNumber")]
        [StringLength(20, MinimumLength = 11, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"09(0[0-9]|1[0-9]|3[1-9]|2[1-9]|9[0-9])-?[0-9]{3}-?[0-9]{4}", ErrorMessage = "The phone number is not valid.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "CreateUserViewModel**Password")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "The password must be at least 6 characters long and a combination of numbers ('0' - '9') and lowercase English letters ('a' - 'z').")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "CreateUserViewModel**Firstname")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "CreateUserViewModel**Lastname")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        [Display(Name = "CreateUserViewModel**ValidFromDateString")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ValidFromDateString { get; set; }

        [Display(Name = "CreateUserViewModel**ValidToDateString")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ValidToDateString { get; set; }

        [Display(Name = "CreateUserViewModel**AccessibleFromPcNames")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public List<string> AccessibleFromPcNames { get; set; }

        [Display(Name = "CreateUserViewModel**AccessibleFromIpAddesses")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public List<string> AccessibleFromIpAddesses { get; set; }

        [Display(Name = "CreateUserViewModel**Avatar")]
        public IFormFile Avatar { get; set; }
    }

    public class EditUserViewModel
    {
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Id { get; set; }

        [Display(Name = "EditUserViewModel**UserName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string UserName { get; set; }

        [Display(Name = "EditUserViewModel**Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(128, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }

        [Display(Name = "EditUserViewModel**PhoneNumber")]
        [StringLength(20, MinimumLength = 11, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "EditUserViewModel**PhoneNumberConfirmed")]
        public bool PhoneNumberConfirmed { get; set; }

        [Display(Name = "EditUserViewModel**Firstname")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "EditUserViewModel**Lastname")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        [Display(Name = "EditUserViewModel**ValidFromDateString")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ValidFromDateString { get; set; }

        [Display(Name = "EditUserViewModel**ValidToDateString")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ValidToDateString { get; set; }

        [Display(Name = "EditUserViewModel**AccessibleFromPcNames")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string AccessibleFromPcNames { get; set; }

        [Display(Name = "EditUserViewModel**AccessibleFromIpAddesses")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string AccessibleFromIpAddesses { get; set; }

        [Display(Name = "EditUserViewModel**Avatar")]
        public string Avatar { get; set; }
    }

    public class ConfirmPhoneNumberViewModel
    {
        [Display(Name = "ConfirmPhoneNumberViewModel**Code")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [RegularExpression(@"^[0-9]{6}$", ErrorMessage = "The entered code is not correct")]
        public string Code { get; set; }


        [Display(Name = "ConfirmPhoneNumberViewModel**PhoneNumber")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(20, MinimumLength = 11, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string PhoneNumber { get; set; }
    }

    public class SendNewCodeViewModel
    {
        [Display(Name = "SendNewCodeViewModel**PhoneNumber")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(20, MinimumLength = 11, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string PhoneNumber { get; set; }
    }
}
