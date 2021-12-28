using MES.Application.Library.SmsSender.Models;
using SmsIrRestfulNetCore;

namespace MES.Application.Library.SmsSender
{
    public static class SmsSender
    {
        public static UltraFastSendRespone Send(SmsSenderModel input)
        {
            var token = new Token().GetToken(input.Key, input.Secret);
            return new UltraFast().Send(token, input.UltraFastSend);
        }
    }
}
