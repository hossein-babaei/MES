using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Data.Message
{
    public class MessageHubUser
    {
        [Key]
        public long Id { get; set; }

        public long MessageHubId { get; set; }
        public MessageHub MessageHub { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    }
}
