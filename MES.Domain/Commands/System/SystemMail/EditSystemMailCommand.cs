namespace MES.Domain.Commands.System.SystemMail
{
    public class EditSystemMailCommand : SystemMailCommand
    {
        public EditSystemMailCommand()
        {

        }

        public EditSystemMailCommand(long id, string attachment, string route, string subject, string mailContent, string receiverAddress, string senderUserId)
        {
            Id = id;
            Attachment = attachment;
            Route = route;
            Subject = subject;
            MailContent = mailContent;
            ReceiverAddress = receiverAddress;
            SenderUserId = senderUserId;
        }
    }
}
