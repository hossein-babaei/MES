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
}
