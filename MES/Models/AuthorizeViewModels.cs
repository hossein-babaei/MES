using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    public class LoginVM
    {
        [Display(Name = "LoginVM**Username")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Username { get; set; }

        [Display(Name = "LoginVM**Password")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [DataType(DataType.Password)]
        [StringLength(64, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Password { get; set; }

        //[Display(Name = "LoginVM**TrustThisDevice")]
        //public bool TrustDevice { get; set; }
    }

    public class ProfileVM
    {
        public string Id { get; set; }

        [Display(Name = "ProfileVM**FirstName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "ProfileVM**LastName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        public string Avatar { get; set; }

        [Display(Name = "ProfileVM**PhoneNumber")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "ProfileVM**Email")]
        [EmailAddress]
        [StringLength(128, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }
    }

    public class ChangePasswordVM
    {
        [DataType(DataType.Password)]
        [Display(Name = "ChangePasswordVM**CurrentPassword")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "The password must be at least 6 characters long and a combination of numbers ('0' - '9') and lowercase English letters ('a' - 'z').")]
        [DataType(DataType.Password)]
        [Display(Name = "ChangePasswordVM**NewPassword")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "ChangePasswordVM**ConfirmNewPassword")]
        [Compare(nameof(NewPassword), ErrorMessage = "Password confirmation doesn't match to new password.")]
        public string ConfirmPassword { get; set; }
    }

    public class EditUserVM
    {
        public string Id { get; set; }

        [Display(Name = "EditUserVM**FirstName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "EditUserVM**LastName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        [Display(Name = "EditUserVM**PhoneNumber")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} must be {1} digits.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "EditUserVM**PhoneNumberConfirmed")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool PhoneNumberConfirmed { get; set; }

        [Display(Name = "EditUserVM**Email")]
        [EmailAddress(ErrorMessage = "Email format is not valid.")]
        [StringLength(265, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }

        [Display(Name = "EditUserVM**EmailConfirmed")]
        public bool EmailConfirmed { get; set; }

        [Display(Name = "EditUserVM**ProfileAvatar")]
        public string Avatar { get; set; }

        public bool LockoutEnabled { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }
    }

    public class CreateUserVM
    {
        [Display(Name = "CreateUserVM**UserRole")]
        public string[] RoleName { get; set; }

        [Display(Name = "CreateUserVM**UserName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Username { get; set; }

        [Display(Name = "CreateUserVM**FirstName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [Display(Name = "CreateUserVM**LastName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        [Display(Name = "CreateUserVM**PhoneNumber")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} must be {1} digits.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "CreateUserVM**Email")]
        [EmailAddress(ErrorMessage = "Email format is not valid.")]
        [StringLength(265, MinimumLength = 5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Email { get; set; }

        [StringLength(100, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "The password must be at least 6 characters long and a combination of numbers ('0' - '9') and lowercase English letters ('a' - 'z').")]
        [DataType(DataType.Password)]
        [Display(Name = "CreateUserVM**Password")]
        public string Password { get; set; }

        public IFormFile Avatar { get; set; }
    }
}
