using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace MES.Application.Library.Extensions
{
    public class EmailSender
    {
        public async Task SendAsync(string email, string subject, string message)
        {
            string smtp = "";
            string userName = "";
            string password = "";
            string displayName = "";


            using SmtpClient SmtpServer = new(smtp);

            MailMessage mail = new();
            mail.From = new MailAddress(userName, displayName);
            mail.To.Add(email);
            mail.Subject = subject;
            mail.Body = message;
            mail.IsBodyHtml = true;

            SmtpServer.Port = 587;
            SmtpServer.Credentials = new NetworkCredential(userName, password);
            SmtpServer.EnableSsl = true;
            await SmtpServer.SendMailAsync(mail);
        }
    }
}
