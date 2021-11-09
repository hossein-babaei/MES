using MES.Application.Library.EmailHelper.Models;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace MES.Application.Library.EmailHelper
{
    public static class EmailSender
    {
        public static void Send(EmailSenderInput input)
        {
            using SmtpClient SmtpServer = new(input.SmtpDomain);

            MailMessage mail = CreateMessage(input);

            SmtpServer.Port = input.SmtpPort;
            SmtpServer.Credentials = new NetworkCredential(input.MailUsername, input.MailPassword);
            SmtpServer.EnableSsl = input.EnableSsl;

            bool isSent = false;
            while (!isSent)
            {
                try
                {
                    SmtpServer.Send(mail);
                    isSent = true;
                }
                catch (SmtpFailedRecipientsException)
                {
                    //for (int i = 0; i < ex.InnerExceptions.Length; i++)
                    //{
                    //    SmtpStatusCode status = ex.InnerExceptions[i].StatusCode;
                    //    if (status == SmtpStatusCode.MailboxBusy)
                    //    {
                    //        SmtpServer.Send(mail);
                    //    }
                    //    else
                    //    {
                    //        Console.WriteLine("Failed to deliver message to {0}",
                    //            ex.InnerExceptions[i].FailedRecipient);
                    //    }
                    //}
                }
                //catch (Exception ex)
                //{
                //    Console.WriteLine("Exception caught in RetryIfBusy(): {0}",
                //            ex.ToString());
                //}
            }
        }

        public static async Task SendAsync(EmailSenderInput input)
        {
            using SmtpClient SmtpServer = new(input.SmtpDomain);

            MailMessage mail = CreateMessage(input);

            SmtpServer.Port = input.SmtpPort;
            SmtpServer.Credentials = new NetworkCredential(input.MailUsername, input.MailPassword);
            SmtpServer.EnableSsl = input.EnableSsl;

            bool isSent = false;
            while (!isSent)
            {
                try
                {
                    await SmtpServer.SendMailAsync(mail);
                    isSent = true;
                }
                catch (SmtpFailedRecipientsException ex)
                {
                    for (int i = 0; i < ex.InnerExceptions.Length; i++)
                    {
                        SmtpStatusCode status = ex.InnerExceptions[i].StatusCode;
                        if (status == SmtpStatusCode.MailboxBusy)
                        {
                            //Console.WriteLine("Delivery failed - retrying in 5 seconds.");
                            System.Threading.Thread.Sleep(5000);
                            //await SmtpServer.SendMailAsync(mail);
                        }
                        //else
                        //{
                        //    Console.WriteLine("Failed to deliver message to {0}",
                        //        ex.InnerExceptions[i].FailedRecipient);
                        //}
                    }
                }
                //catch (Exception ex)
                //{
                //    Console.WriteLine("Exception caught in RetryIfBusy(): {0}",
                //            ex.ToString());
                //}
            }
        }

        private static MailMessage CreateMessage(EmailSenderInput input)
        {
            MailMessage mail = new();
            mail.From = new MailAddress(input.MailAddress, input.MailDisplayName);
            mail.Subject = input.Subject;
            mail.Body = input.EmailContent;
            mail.IsBodyHtml = true;

            foreach (var receiver in input.Receivers)
                switch (receiver.Type)
                {
                    case Enums.EmailReceiverType.To:
                        mail.To.Add(receiver.Address);
                        break;
                    case Enums.EmailReceiverType.CC:
                        mail.CC.Add(receiver.Address);
                        break;
                    case Enums.EmailReceiverType.BCC:
                        mail.Bcc.Add(receiver.Address);
                        break;
                    default:
                        break;
                }


            if (input.Attachments.Any())
                foreach (var attachment in input.Attachments)
                    if (File.Exists(attachment.Path))
                    {
                        if (!attachment.IsNameWithExtension)
                            attachment.FileName += attachment.Extension;

                        var fileBytes = File.ReadAllBytes(attachment.Path);

                        using var ms = new MemoryStream();
                        fileBytes.CopyTo(ms.ToArray(), 0);

                        var a = new Attachment(ms, attachment.FileName);

                        mail.Attachments.Add(a);
                    }
            return mail;
        }
    }
}
