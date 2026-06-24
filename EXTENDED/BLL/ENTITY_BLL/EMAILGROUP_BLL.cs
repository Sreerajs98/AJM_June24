/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Utils;
using System.Net.Mail;

namespace  AJM.BusinessLogicLayer
{   
    public partial class EMAILGROUP_BLL 
    {
        //public bool NotifyStatusChangeAlert(ISourceInfo source, int? StatusId)
        //{
        //    bool SentSuccessfull = false;
        //    var desiredStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(StatusId);
        //    if (desiredStatus.EMAILGROUPID != null)
        //    {               
        //        try
        //        {
        //            NotifyEmailGroup(desiredStatus.EMAILGROUPID, desiredStatus.STATUSCODE + " Alert [ " + source.SourceCode + " ]");
        //            SentSuccessfull = true;
        //        }
        //        catch (Exception ee)
        //        {
        //            SentSuccessfull = false;
        //        }
        //        return SentSuccessfull;
        //    }
        //    else
        //        return false;
        //}

        //public void NotifyUserByEmail(string EmailAddress, string Subject)
        //{
        //    if (string.IsNullOrEmpty(EmailAddress)) return;

        //    MailMessage mail = new MailMessage();
        //    mail.To.Add(EmailAddress);
        //    mail.Subject = Subject;
        //    mail.Body = "<h1> Alert ! </h1>";
        //    mail.IsBodyHtml = true;
        //    EmailSender.SendEmail(mail);
        //}
       
        
        public void NotifyEmailGroup(int? EmailGroupId, string Subject)
        {            
            if (EmailGroupId == null) return;

            List<EMAILGROUPPARTICIPANT> members = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(EmailGroupId);
            var emailGroup = DAL.SelectBy_PK(EmailGroupId);

            MailMessage mail = new MailMessage();

            foreach (EMAILGROUPPARTICIPANT member in members)
            {
                if (member.ISACTIVE == true)
                {
                    if (member.DELIVERYTYPE == "TO")
                        mail.To.Add(member.EMAILADDRESS);

                    if (member.DELIVERYTYPE == "CC")
                        mail.CC.Add(member.EMAILADDRESS);
                }
            }

            mail.Subject = Subject;
            mail.Body = emailGroup.EMAILTEMPLATE;
            mail.IsBodyHtml = true;

            //Email Template needs to be Drafted before  enabling this alert.
           // EmailSender.SendEmail(mail);
        }
                   
    }
}