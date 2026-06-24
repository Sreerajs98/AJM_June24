using AJM.Entities;
using Securities.BLL;
using Securities.BusinessLogicLayer;
using Securities.Entities;
using System.IO;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Utils;

namespace AJM.BusinessLogicLayer
{
    public static class AJM_ALERTS_BLL
    {
        public static string Notify_NextApproverRoleUsers(REQUEST_ALERT alertInfo, int?[] userIds)
        {
            string htmlTemplate = File.ReadAllText(@"DEPENDENCIES/Templates/Emails_Templates/Request_Approval_Required_Template.html");

            htmlTemplate = ReplaceParamsInRequestTemplate(alertInfo, htmlTemplate);

            if (userIds.Length != 0)
            {
                MailMessage msg = new MailMessage();
                List<USER> selectedUsers = USER_BLL.MyBLL.GetSelectedUsers(userIds);
                foreach (USER usr in selectedUsers)
                {
                    if (!string.IsNullOrEmpty(usr.EMAIL))
                        msg.To.Add(usr.EMAIL);
                }
                if (!string.IsNullOrEmpty(alertInfo.REQUESTEREMAIL))
                    msg.CC.Add(new MailAddress(alertInfo.REQUESTEREMAIL));

                msg.IsBodyHtml = true;

                // PIM - SC Approval Requested, Jobs [PK-A2002,SC-A3009]
                // PIM - SC Status Change Request Approved, Jobs [PK-A2002,SC-A3009]
                msg.Subject = "AJM - " + string.Join(",", alertInfo.JOBS_AFFECTED.Distinct().ToArray()) + " - " + alertInfo.REQUESTEDSTATUS + " Approval Requested.";
                msg.Body = htmlTemplate;

                if (msg.To.Count > 0)
                {
                    EmailSender.SendEmail(msg);
                    return "Approver Notified";
                }
                else
                    return "No Email was found to Notify in the Workflow User";

            }
            else
                return "No User in Workflow to Notify ";
        }
        public static string Notify_RequestInitiation(REQUEST_ALERT alertInfo )
        {
            int? EmailGroupId = 14;
            string htmlTemplate = File.ReadAllText(@"DEPENDENCIES/Templates/Emails_Templates/Request_Initiated_Template.html");

            // string htmlTemplate = EMAILGROUP_BLL.MyBLL.DAL.SelectBy_PK(EmailGroupId).EMAILTEMPLATE;
            htmlTemplate = ReplaceParamsInRequestTemplate(alertInfo, htmlTemplate);

            //var emailGroup = EMAILGROUP_BLL.MyBLL.DAL.SelectBy_PK(EmailGroupId);
            List<EMAILGROUPPARTICIPANT> members = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(EmailGroupId);
            MailMessage mail = PrepareMailMessage(members , alertInfo.JOBS_AFFECTED); 
           
            //if (!string.IsNullOrEmpty(alertInfo.REQUESTEREMAIL))
            //    if (!(mail.CC.Contains(new MailAddress(alertInfo.REQUESTEREMAIL))))
            //          mail.CC.Add(new MailAddress(alertInfo.REQUESTEREMAIL));

            mail.IsBodyHtml = true;
            // mail.Subject = "PIM - "+alertInfo.REQUESTEDSTATUS+ " Status Change Request Approved, ";
            mail.Subject = "AJM - " + string.Join(",", alertInfo.JOBS_AFFECTED.Distinct().ToArray()) + " - " + alertInfo.REQUESTEDSTATUS + " Request Initiated.";
            //  mail.Subject += "Jobs [" + string.Join(",", alertInfo.JOBS_AFFECTED.ToArray()) + "]";
            mail.Body = htmlTemplate;
            EmailSender.SendEmail(mail);
            return "Approver Notified";
        }
        public static string Notify_RequestCompletion(REQUEST_ALERT alertInfo, int? EmailGroupId)
        {
            string htmlTemplate = File.ReadAllText(@"DEPENDENCIES/Templates/Emails_Templates/Request_Approved_Template.html");

            // string htmlTemplate = EMAILGROUP_BLL.MyBLL.DAL.SelectBy_PK(EmailGroupId).EMAILTEMPLATE;
            htmlTemplate = ReplaceParamsInRequestTemplate(alertInfo, htmlTemplate);
            var emailGroup = EMAILGROUP_BLL.MyBLL.DAL.SelectBy_PK(EmailGroupId);        
            List<EMAILGROUPPARTICIPANT> members = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(EmailGroupId);
            MailMessage mail = PrepareMailMessage(members,alertInfo.JOBS_AFFECTED); 

            //if (!string.IsNullOrEmpty(alertInfo.REQUESTEREMAIL))
            //    mail.CC.Add(new MailAddress(alertInfo.REQUESTEREMAIL));

            mail.IsBodyHtml = true;
            // mail.Subject = "PIM - "+alertInfo.REQUESTEDSTATUS+ " Status Change Request Approved, ";
            mail.Subject = "AJM - " + string.Join(",", alertInfo.JOBS_AFFECTED.Distinct().ToArray()) + " - " + alertInfo.REQUESTEDSTATUS + " Request Approved.";
            //  mail.Subject += "Jobs [" + string.Join(",", alertInfo.JOBS_AFFECTED.ToArray()) + "]";
            mail.Body = htmlTemplate;
            EmailSender.SendEmail(mail);
            return "Approver Notified";
        }
       
        public static bool NotifyStatusChangeAlert(STATUS_ALERT alertInfo) 
        {
            bool SentSuccessfull = false;
            try
            {
                string htmlTemplate = File.ReadAllText(@"DEPENDENCIES/Templates/Emails_Templates/StatusChangeUpdate_Template.html");

                // string htmlTemplate = EMAILGROUP_BLL.MyBLL.DAL.SelectBy_PK(EmailGroupId).EMAILTEMPLATE;
                htmlTemplate = ReplaceParamsInStatusChangeTemplate(alertInfo, htmlTemplate);

                var emailGroup = EMAILGROUP_BLL.MyBLL.DAL.SelectBy_PK(alertInfo.EmailGroupId);

                List<EMAILGROUPPARTICIPANT> members = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(alertInfo.EmailGroupId);
                MailMessage mail = PrepareMailMessage(members , alertInfo.TARGETSOURCE);
                
                mail.IsBodyHtml = true;
                // mail.Subject = "PIM - "+alertInfo.REQUESTEDSTATUS+ " Status Change Request Approved, ";
                mail.Subject = "AJM - " + string.Join(",", alertInfo.TARGETSOURCE.Distinct().ToArray()) + " - " + alertInfo.NEWSTATUS + " Status Updated.";
                //  mail.Subject += "Jobs [" + string.Join(",", alertInfo.JOBS_AFFECTED.ToArray()) + "]";
                mail.Body = htmlTemplate;
                EmailSender.SendEmail(mail);
                return true;
            }
            catch (Exception ee)
            {
                SentSuccessfull = false;
            }
            return SentSuccessfull;           
        }

        private static string ReplaceParamsInRequestTemplate(REQUEST_ALERT alertInfo, string htmlTemplate)
        {
            htmlTemplate = htmlTemplate.Replace("@prmRequestId", alertInfo.REQUESTID.ToString());
            htmlTemplate = htmlTemplate.Replace("@prmRequestorName", alertInfo.REQUESTERNAME);
            htmlTemplate = htmlTemplate.Replace("@prmRequestedStatus", alertInfo.REQUESTEDSTATUS);
            htmlTemplate = htmlTemplate.Replace("@prmRequestedDate", alertInfo.REQUESTEDDATE.ToString());

            string phasesHtml = "";
            foreach (string str in alertInfo.PHASES_AFFECTED)
            {
                phasesHtml += @"<tr><td>" + str + "</td></tr>";
            }
            htmlTemplate = htmlTemplate.Replace("@prmPhasesAffected", phasesHtml);
            return htmlTemplate;
        }
        private static string ReplaceParamsInStatusChangeTemplate(STATUS_ALERT alertInfo, string htmlTemplate)
        {
            htmlTemplate = htmlTemplate.Replace("@prmNEWSTATUS", alertInfo.NEWSTATUS.ToString());
            htmlTemplate = htmlTemplate.Replace("@prmUPDATEDBY", alertInfo.UPDATEDBY);
            htmlTemplate = htmlTemplate.Replace("@prmUPDATEDATE", alertInfo.UPDATEDATE.ToString());
            htmlTemplate = htmlTemplate.Replace("@prmOLDSTATUS", alertInfo.OLDSTATUS);           
            htmlTemplate = htmlTemplate.Replace("@prmTARGETSOURCE", string.Join(",",alertInfo.TARGETSOURCE.ToList()));
            htmlTemplate = htmlTemplate.Replace("@prmSTATUSCHANGER_EMAIL", AppSession.CurrentUser.EMAIL);

            string actionDateHtml = "";
            if( alertInfo.ACTIONDATE != null)
            {
                actionDateHtml = "<tr><td style=\"padding: 10px;background-color:whitesmoke\">Status Action Date</td>";
                 actionDateHtml +="    <td style=\"padding: 10px;\">"+alertInfo.ACTIONDATE.Value.Date.ToShortDateString()+"</td></tr>";
                //actionDateHtml += @"<tr><td>" +  + "</td></tr>";
            }
            htmlTemplate = htmlTemplate.Replace("@prmActionDate", actionDateHtml);

            //string phasesHtml = "";
            //foreach (string str in alertInfo.PHASES_AFFECTED)
            //{
            //    phasesHtml += @"<tr><td>" + str + "</td></tr>";
            //}
            //htmlTemplate = htmlTemplate.Replace("@prmPhasesAffected", phasesHtml);
            return htmlTemplate;
        }

        private static MailMessage PrepareMailMessage(List<EMAILGROUPPARTICIPANT> members, List<string> TargetSources)
        {
            MailMessage mailMessage = new MailMessage();

            // Add Email Group Participants to mail Message.

            foreach (EMAILGROUPPARTICIPANT member in members)
            {
                if (member.ISACTIVE == true)
                {                   
                    if (string.IsNullOrEmpty(member.EMAILADDRESS)) continue;

                    if (member.DELIVERYTYPE == "TO")
                    {
                        if (!(mailMessage.To.Contains(new MailAddress(member.EMAILADDRESS, member.DISPLAYNAME))))
                            mailMessage.To.Add(new MailAddress(member.EMAILADDRESS, member.DISPLAYNAME));
                    }
                    else
                    {
                        if (member.DELIVERYTYPE == "CC")
                        {
                            if (!(mailMessage.To.Contains(new MailAddress(member.EMAILADDRESS, member.DISPLAYNAME)))
                                &&
                                !(mailMessage.CC.Contains(new MailAddress(member.EMAILADDRESS, member.DISPLAYNAME)))
                               )
                                mailMessage.CC.Add(new MailAddress(member.EMAILADDRESS, member.DISPLAYNAME));
                        }
                    }
                }
            }
            // Add Relevant PMD Engineer Email Address.
            var distinctJobCodes = TargetSources.Where(source => source.Length >= 8)
                                                .Select(source => source.Substring(0, 8))
                                                .Distinct().ToList();

            foreach (var jobNumber in distinctJobCodes)
            {
                string pmdEngEmail = EMPLOOKUP_BLL.MyBLL.GetPMEngEmail(jobNumber);
                if (!string.IsNullOrEmpty(pmdEngEmail))
                {
                    if (!(mailMessage.To.Contains(new MailAddress(pmdEngEmail.Trim())))
                                &&
                                !(mailMessage.CC.Contains(new MailAddress(pmdEngEmail.Trim())))
                               )
                        mailMessage.To.Add(new MailAddress(pmdEngEmail.Trim()));
                }
            }

            // Add Status Change Initiator Email.
            if (!string.IsNullOrEmpty(AppSession.CurrentUser.EMAIL))
                if (!(mailMessage.To.Contains(new MailAddress(AppSession.CurrentUser.EMAIL.Trim())))
                               &&
                               !(mailMessage.CC.Contains(new MailAddress(AppSession.CurrentUser.EMAIL.Trim())))
                   )
                    mailMessage.CC.Add(new MailAddress(AppSession.CurrentUser.EMAIL.Trim()));
            return mailMessage;
        }

        public static MailMessage PrepareBulkMailRecipients(List<EMAILGROUPPARTICIPANT> members , string buildingCode)
        {
            MailMessage mailMessage = new MailMessage();

            if (members == null || members.Count() <= 0)
                return null;
            else
                members = members.Where(e => e.ISACTIVE == true).Distinct().ToList();


            // Add Email Group Participants to mail Message.

            foreach (EMAILGROUPPARTICIPANT member in members)
            {

                if (string.IsNullOrEmpty(member.EMAILADDRESS)) continue;

                if (member.DELIVERYTYPE == "TO")
                {
                    if (!(mailMessage.To.Contains(new MailAddress(member.EMAILADDRESS.Trim(), member.DISPLAYNAME))))
                        mailMessage.To.Add(new MailAddress(member.EMAILADDRESS.Trim(), member.DISPLAYNAME));
                }
                else
                {
                    if (member.DELIVERYTYPE == "CC")
                    {
                        if (!(mailMessage.To.Contains(new MailAddress(member.EMAILADDRESS.Trim(), member.DISPLAYNAME)))
                            &&
                            !(mailMessage.CC.Contains(new MailAddress(member.EMAILADDRESS.Trim(), member.DISPLAYNAME)))
                           )
                            mailMessage.CC.Add(new MailAddress(member.EMAILADDRESS.Trim(), member.DISPLAYNAME));
                    }
                }
            }

            string jobCode = buildingCode.Substring(0, buildingCode.LastIndexOf("-"));
            bool jobCodeIsValid = Regex.IsMatch(
                            jobCode,
                            @"^[A-Z]{2}-[A-Z]\d{4}$",
                            RegexOptions.IgnoreCase
                        );
            if(jobCodeIsValid)
            {           
                string pmdEngEmail = EMPLOOKUP_BLL.MyBLL.GetPMEngEmail(jobCode);
                if (!string.IsNullOrEmpty(pmdEngEmail))
                {
                    if (!(mailMessage.To.Contains(new MailAddress(pmdEngEmail)))
                                &&
                                !(mailMessage.CC.Contains(new MailAddress(pmdEngEmail.Trim())))
                               )
                        mailMessage.To.Add(new MailAddress(pmdEngEmail.Trim()));
                }
            }

            // Add Status Change Initiator Email.
            if (AppSession.CurrentUser != null)
            {
                if (!string.IsNullOrEmpty(AppSession.CurrentUser.EMAIL.Trim()))
                    if (!(mailMessage.To.Contains(new MailAddress(AppSession.CurrentUser.EMAIL.Trim())))
                                   &&
                                   !(mailMessage.CC.Contains(new MailAddress(AppSession.CurrentUser.EMAIL.Trim())))
                       )
                        mailMessage.CC.Add(new MailAddress(AppSession.CurrentUser.EMAIL.Trim()));
            }
            return mailMessage;
        }     
    }
}
