using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Message
{
    [Index(nameof(RowId), IsUnique = true)]
    public class MessageGroup
    {
        [Key]
        public long Id { get; set; }

        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }

        [Display(Name = "MessageGroup**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "MessageGroup**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(MessageGroupTypes))]
        public MessageGroupTypes Type { get; set; }

        [Display(Name = "MessageGroup**Avatar")]
        [StringLength(64)]
        public string Avatar { get; set; }

        [Display(Name = "MessageGroup**OwnerUserId")]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string OwnerUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(MessageRoom))]
        public long MessageRoomId { get; set; }
        public MessageRoom MessageRoom { get; set; }


        [Required]
        [IgnoreProperty]
        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [IgnoreProperty]
        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}
