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
}
