using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Utils
{
    public class EmailSender 
    {

        public static bool EmailAlertsEnabled = true;

        //public static string username = "pim@acero.ae";
        //public static string password = "M!a@23inF";

        public static string username = "ajm@acero.ae";
        public static string password = "M$a@24inT";

        //public static string username = "raz.muhammad@acero.ae";
        //public static string password = "Pa55word";

        public static void Send_AceroTest_Email()
        {
            MailMessage mailMsg = new MailMessage();
            mailMsg.Subject = "Test mail from AJM new";
            mailMsg.Body = "Hello AJM";
            mailMsg.From = new MailAddress(username);
            mailMsg.To.Add(new MailAddress("raz.muhammad@acero.ae"));


            //var tmpEmails = AJM.BusinessLogicLayer.EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(15);
            //foreach(var eml in tmpEmails)
            //{
            //    mailMsg.CC.Add(new MailAddress(eml.EMAILADDRESS));
            //}

            //mailMsg.To.Add(new MailAddress("Iqbal.ansari@acero.ae"));
            mailMsg.IsBodyHtml = true;

            try
            {
                SmtpClient smtpClient = new SmtpClient()
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential(username, password)
                };
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                //mailMsg.From = new MailAddress(username); 
                //mailMsg.IsBodyHtml = true;                   
                smtpClient.Send(mailMsg);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Email Sending Failed !" + ex.Message);
            }
        }

        public async static void Send_RazTest_Email()
        {
            MailMessage mailMsg = new MailMessage();
            mailMsg.Subject = "Test mail from AJM";
            mailMsg.Body = "Hello AJM";
            mailMsg.From = new MailAddress("echallan@indequipments.com");
            mailMsg.To.Add(new MailAddress("info@najumsoft.pk"));            
            mailMsg.IsBodyHtml = true;

            if (EmailAlertsEnabled)
            {
                try
                {
                    SmtpClient smtpClient = new SmtpClient()
                    {
                        Host = "mail.indequipments.com",
                        Port = 25,
                       // EnableSsl = true,
                        Credentials = new NetworkCredential("echallan@indequipments.com", "Hello786!!")
                    };
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    mailMsg.From = new MailAddress("echallan@indequipments.com"); 
                    mailMsg.IsBodyHtml = true;                   
                    smtpClient.Send(mailMsg);

                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Email Sending Failed !" + ex.Message);
                }
            }
        }
   
        public static void SendEmail(MailMessage mailMsg)
        {
            if (EmailAlertsEnabled)
            {
                try
                {
                    SmtpClient smtpClient = new SmtpClient()
                    {
                        Host = "smtp.office365.com",
                        Port = 587,
                        EnableSsl = true,
                        Credentials = new NetworkCredential(username, password)
                    };
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    mailMsg.From = new MailAddress(username);
                    mailMsg.IsBodyHtml = true;
                    smtpClient.Send(mailMsg);  

                    // Working code for app email tests.

                    //SmtpClient smtpClient = new SmtpClient()
                    //{
                    //    Host = "mail.indequipments.com",
                    //    Port = 25,
                    //    // EnableSsl = true,
                    //    Credentials = new NetworkCredential("echallan@indequipments.com", "Hello786!!")
                    //};
                    //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    //mailMsg.From = new MailAddress("echallan@indequipments.com"); 
                    //mailMsg.IsBodyHtml = true;                   
                    //await smtpClient.SendMailAsync(mailMsg);
                  
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Email Sending Failed !"+ex.Message);
                }
            }
            else
            {
                SmtpClient smtpClient = new SmtpClient()
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential(username, password)
                };
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                mailMsg.From = new MailAddress(username);
                mailMsg.To.Clear();
                mailMsg.To.Add( new MailAddress("raz.muhammad@acero.ae"));
                mailMsg.IsBodyHtml = true;
                smtpClient.Send(mailMsg);  
            }
        }
    
        public static void SendEmail(string email, string subject, string htmlMessage)
        {
            if (EmailAlertsEnabled)
            {
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress(username);
                    mail.To.Add(email);
                    mail.Subject = subject;                   
                    mail.Body = htmlMessage;
                    SendEmail(mail);                   
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Email Sending Failed !");
                }
            }
        }

        private static void Send_BulkEmailUpdated(string subject, string htmlMessage)
        {
            MailMessage mailMsg = new MailMessage();
            mailMsg.Subject = subject;
            mailMsg.Body = htmlMessage;
            mailMsg.From = new MailAddress(username);
            mailMsg.To.Add(new MailAddress("raz.muhammad@acero.ae"));
         // mailMsg.To.Add(new MailAddress("khalil.ibrahim@acero.ae"));
         // mailMsg.To.Add(new MailAddress("pramod.maharajan@acero.ae"));

            //mailMsg.To.Add(new MailAddress("Iqbal.ansari@acero.ae"));
            mailMsg.IsBodyHtml = true;

            try
            {
                SmtpClient smtpClient = new SmtpClient()
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential(username, password)
                };
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                //mailMsg.From = new MailAddress(username); 
                //mailMsg.IsBodyHtml = true;                   
                smtpClient.Send(mailMsg);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Email Sending Failed !" + ex.Message);
            }
        }
   
    }
}

