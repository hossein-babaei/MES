using MES.Domain.Models.Message;
using MES.Domain.Models.Scheduler;
using MES.Domain.Models.System;
using MES.Domain.Models.Workflow;
using MES.Domain.Models.WorkflowProcess;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [Display(Name = "ApplicationUser**First Name")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Firstname { get; set; }

        [PersonalData]
        [Display(Name = "ApplicationUser**Last Name")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Lastname { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.Now;

        [StringLength(256)]
        public string LockoutReason { get; set; }

        [StringLength(50)]
        public string Avatar { get; set; }

        [StringLength(36)]
        public string ApiAccessKey { get; set; }

        public DateTime? ApiAccessKeyGenerateTime { get; set; }

        public DateTime ValidFrom { get; set; } = DateTime.Now;

        public DateTime? ValidTo { get; set; }

        [Display(Name = "ApplicationUser**AccessibleFromPcNames")]
        public string AccessibleFromPcNames { get; set; }

        [Display(Name = "ApplicationUser**AccessibleFromIpAddesses")]
        public string AccessibleFromIpAddesses { get; set; }

        [Display(Name = "ApplicationUser**WindowsUser")]
        public string WindowsUser { get; set; }

        [Display(Name = "ApplicationUser**NavigationMapTypeRowId")]
        [StringLength(50)]
        public string NavigationMapTypeRowId { get; set; }


        public ICollection<SystemAttachment> SystemAttachment_UploadedByUserId { get; set; }
        public ICollection<SystemHelp> SystemHelps_UserId { get; set; }
        public ICollection<SystemFunction> SystemFunctions_CreatorId { get; set; }
        public MessageUsersStatus MessageUsersStatus { get; set; }
        public ICollection<Message.Message> Messages_SenderId { get; set; }
        public ICollection<MessageRecipient> MessageRecipients_UserId { get; set; }
        public ICollection<MessageRoomUser> MessageRoomUsers_UserId { get; set; }
        public ICollection<MessageGroup> MessageGroups_OwnerUserId { get; set; }
        public ICollection<SchedulerAction> SchedulerActions_UserId { get; set; }
        public ICollection<SystemMail> SystemMails_SenderUserId { get; set; }
        public ICollection<SystemModelSearchDefault> SearchDefaults_UserId { get; set; }
        public ICollection<SupportTicketingMessage> SupportTicketingMessages_SenderId { get; set; }
        public ICollection<SupportTicketingSupporter> SupportTicketingSupporters_UserId { get; set; }
        public ICollection<SystemSecurityUserPermission> SystemSecurityUserPermissions_UserId { get; set; }
        public ICollection<WorkflowInfo> WorkflowInfo_CreatorId { get; set; }
        public ICollection<WorkflowInfo> WorkflowInfo_ModifierId { get; set; }
        public ICollection<WorkflowStep> WorkflowStep_CreatorId { get; set; }
        public ICollection<WorkflowStep> WorkflowStep_ModifierId { get; set; }
        public ICollection<WorkflowProcessTemplate> WorkflowProcessTemplate_ModifierId { get; set; }
        public ICollection<WorkflowProcessTemplate> WorkflowProcessTemplate_CreatorId { get; set; }
        public ICollection<WorkflowRecipient> WorkflowRecipients_ReceiverUserId { get; set; }
    }
}
