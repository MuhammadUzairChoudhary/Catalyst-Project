using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;

namespace CatalystProj
{
    internal class EmailSendingService
    {
        string from, password;
        public EmailSendingService(string from, string password)
        {
            this.from = from;
            this.password = password;  
        }

        public void SendMail(string to, string subject, string body)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(from);
                mail.To.Add(to);
                mail.Subject = subject;
                mail.Body = body;
                //mail.Body = "Dear @std_name,";
                //string str = "Congratulations, You have been selected as @assistant_role for the course @crs_name @crs_code. Kindly contant @ins_name for further guidance.";
                mail.IsBodyHtml = false;
                //mail.Attachments.Add(new Attachment("C:\\file.zip"));
                //"ykxi vxgg zcyx gtcr"
                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(from, password);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }
    }
}
