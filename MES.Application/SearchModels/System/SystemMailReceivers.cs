using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemMailReceiversSearchModel
    {
        public long Id { get; set; }

        [EnumDataType(typeof(EmailReceiverType))]
        public EmailReceiverType Type { get; set; }

        [ForeignKey(nameof(SystemMail))]
        public long SystemMailId { get; set; }
        public SystemMailSearchModel SystemMail { get; set; }
    }
}
