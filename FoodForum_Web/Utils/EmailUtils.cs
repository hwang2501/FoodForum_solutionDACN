using System.Net.Mail;
using System.Net;

namespace FoodForum_Web.Utils
{
    public class EmailUtils
    {
        public static async Task<int> SendEmail(string senderEmail, string senderEmailPass, string toEmail, string title, string body)
        {
            string smtpServer = "smtp.gmail.com";
            int smtpPort = 587;
            SmtpClient smtpClient = new SmtpClient(smtpServer);
            smtpClient.Port = smtpPort;
            smtpClient.Credentials = new NetworkCredential(senderEmail, senderEmailPass);
            smtpClient.EnableSsl = true;

            MailMessage mailMessage = new MailMessage(senderEmail, toEmail);
            mailMessage.Subject = title;
            mailMessage.IsBodyHtml = true;
            mailMessage.Body = body;

            try
            {
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                return -1;
            }
            return 1;
        }
    }
}
