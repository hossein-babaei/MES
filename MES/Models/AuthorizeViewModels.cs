using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Models
{
    public class LoginVM
    {
        [Display(Name = "Login**Username")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Username { get; set; }

        [Display(Name = "Login**Password")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [DataType(DataType.Password)]
        [StringLength(64, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Password { get; set; }

        //[Display(Name = "Login**TrustThisDevice")]
        //public bool TrustDevice { get; set; }
    }

    public class ProfileVM
    {
        public string Id { get; set; }

        [Display(Name = "ApplicationUser**FirstName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "ApplicationUser**LastName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        public string Avatar { get; set; }

        [Display(Name = "ApplicationUser**PhoneNumber")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "ApplicationUser**Email")]
        [EmailAddress]
        [StringLength(128, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }
    }

    public class ChangePasswordVM
    {
        [DataType(DataType.Password)]
        [Display(Name = "Current Password")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "The password must be at least 6 characters long and a combination of numbers ('0' - '9') and lowercase English letters ('a' - 'z').")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Password confirmation doesn't match to new password.")]
        public string ConfirmPassword { get; set; }
    }

    public class EditUserVM
    {
        public string Id { get; set; }

        [Display(Name = "First name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "Last name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        [Display(Name = "Phone number")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} must be {1} digits.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Phone number confirmed")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool PhoneNumberConfirmed { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email format is not valid.")]
        [StringLength(265, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }

        [Display(Name = "Email confirmed")]
        public bool EmailConfirmed { get; set; }

        [Display(Name = "Profile avatar")]
        public string Avatar { get; set; }

        public bool LockoutEnabled { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }
    }

    public class CreateUserVM
    {
        [Display(Name = "User role")]
        public string[] RoleName { get; set; }

        [Display(Name = "Username")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Username { get; set; }

        [Display(Name = "First name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "Last name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        [Display(Name = "Phone number")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} must be {1} digits.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email format is not valid.")]
        [StringLength(265, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }

        [StringLength(100, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "The password must be at least 6 characters long and a combination of numbers ('0' - '9') and lowercase English letters ('a' - 'z').")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        public IFormFile Avatar { get; set; }
    }
}
