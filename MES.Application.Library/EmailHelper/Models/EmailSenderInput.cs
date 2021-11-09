using System.Collections.Generic;

namespace MES.Application.Library.EmailHelper.Models
{
    public class EmailSenderInput
    {
        public List<EmailReceivers> Receivers { get; set; }
        public string Subject { get; set; }
        public string EmailContent { get; set; }
        public List<EmailAttachment> Attachments { get; set; }
        public string SmtpDomain { get; set; }
        public int SmtpPort { get; set; }
        public string MailAddress { get; set; }
        public string MailUsername { get; set; }
        public string MailPassword { get; set; }
        public string MailDisplayName { get; set; }
        public bool EnableSsl{ get; set; }
    }
}
