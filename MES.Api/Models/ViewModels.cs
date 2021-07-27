using System.ComponentModel.DataAnnotations;

namespace MES.Api.Models
{
    public class LoginVM
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string ApiAccessKey { get; set; }
    }
}
