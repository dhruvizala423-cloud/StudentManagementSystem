using System.Net;
using System.Net.Mail;

namespace StudentManagementSystem.Helper
{
    public class EmailSender
    {
        public static bool SendMail(string to, string subject, string message)
        {
            MailMessage msg = new MailMessage();
            SmtpClient smtpClient = new SmtpClient();
            msg.From = new MailAddress("dhruvizala423@gmail.com");
            msg.To.Add(to);
            msg.Subject = subject;
            msg.Body = message;
            msg.IsBodyHtml = true;



            smtpClient.Port = 587;
            smtpClient.Host = "smtp.gmail.com";
            smtpClient.EnableSsl = true;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential("dhruvizala423@gmail.com", "tzhl akpu ylye sxjg");
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

            try
            {
                smtpClient.Send(msg);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return false;




        }

    }
}
