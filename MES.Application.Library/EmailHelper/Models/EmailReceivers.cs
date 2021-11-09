using MES.Application.Library.Enums;

namespace MES.Application.Library.EmailHelper.Models
{
    public class EmailReceivers
    {
        public string Address { get; set; }
        public EmailReceiverType Type { get; set; }
    }
}
