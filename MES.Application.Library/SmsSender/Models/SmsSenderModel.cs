using SmsIrRestfulNetCore;

namespace MES.Application.Library.SmsSender.Models
{
    public class SmsSenderModel
    {
        public string Key { get; set; }
        public string Secret { get; set; }
        public UltraFastSend UltraFastSend { get; set; }
    }
}
