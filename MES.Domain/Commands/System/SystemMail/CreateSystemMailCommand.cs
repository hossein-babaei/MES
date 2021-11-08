namespace MES.Domain.Commands.System.SystemMail
{
    public class CreateSystemMailCommand : SystemMailCommand
    {
        public CreateSystemMailCommand()
        {

        }

        public CreateSystemMailCommand(string attachment, string route, string subject, string mailContent, string receiverAddress, string senderUserId)
        {
            Attachment = attachment;
            Route = route;
            Subject = subject;
            MailContent = mailContent;
            ReceiverAddress = receiverAddress;
            SenderUserId = senderUserId;
        }
    }
}
