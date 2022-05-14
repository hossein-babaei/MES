using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SupportTicketingRoomSearchModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public string TicketCode { get; set; }
        public string Subject { get; set; }
        public SupportTicketingStatus Status { get; set; } = SupportTicketingStatus.Open;
        public string StartedByUserId { get; set; }
        public string EndedByUserId { get; set; }

        [ForeignKey(nameof(Supporter))]
        public long SupporterId { get; set; }
        public SupportTicketingSupporterSearchModel Supporter { get; set; }

        [ForeignKey(nameof(SupportTicketingType))]
        public long SupportTicketingTypeId { get; set; }
        public SupportTicketingTypeSearchModel SupportTicketingType { get; set; }

        [ForeignKey(nameof(SystemSubModule))]
        public long SubModuleId { get; set; }
        public SystemSubModuleSearchModel SystemSubModule { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long FunctionId { get; set; }
        public SystemFunctionSearchModel SystemFunction { get; set; }


        public ICollection<SupportTicketingMessageSearchModel> SupportTicketingMessages_SupportTicketingRoomId { get; set; }
    }

    [SearchModelPath("/SupportTicketing/Index_Search", "")]
    public class SupportTicketingListSearchModel
    {
        public string TicketCode { get; set; }

        [SelectedByDefaultForSearch]
        public string Subject { get; set; }

        [EnumDataType(typeof(SupportTicketingStatus))]
        public SupportTicketingStatus Status { get; set; }
        public string StarterName { get; set; }
        public string SupportTicketingTypeTitle { get; set; }
        public string SubModuleName { get; set; }
        public string FunctionName { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    [SearchModelPath("/SupportTicketing/MyTickets_Search", "")]
    public class UserSupportTicketingListSearchModel
    {
        public string TicketCode { get; set; }

        [SelectedByDefaultForSearch]
        public string Subject { get; set; }

        [EnumDataType(typeof(SupportTicketingStatus))]
        public SupportTicketingStatus Status { get; set; }
        public string SupporterNickName { get; set; }
        public string SupportTicketingTypeTitle { get; set; }
        public string SubModuleName { get; set; }
        public string FunctionName { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
