using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;

namespace MES.Application.SearchModels.Message
{
    [SearchModelPath("/Chat/UserGroups_Search", "")]
    public class MessageGroupSearchModel
    {
        //public long Id { get; set; }
        //public DateTime ValidFrom { get; set; } = DateTime.Now;
        //public DateTime? ValidTo { get; set; }
        public string Title { get; set; }
        //public MessageGroupTypes Type { get; set; }
        //public string Avatar { get; set; }
        //public string OwnerUserId { get; set; }
        //public ApplicationUserSearchModel ApplicationUser { get; set; }
        //public long MessageRoomId { get; set; }
       // public MessageRoomSearchModel MessageRoom { get; set; }
    }

    [SearchModelPath("/Chat/GroupManager_Search", "")]
    public class MessagePublicGroupSearchModel
    {
        public string Title { get; set; }
        public string OwnerName { get; set; }
        public DateTime ValidFrom { get; set; }
    }
}
