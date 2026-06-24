using AJM.DataAccessLogic;
using AJM.Entities;
using AJM.Extended.DTOs;
using AJM.Extended.Utils;
using AJM.Utils;
using DevExpress.CodeParser;
using DevExpress.XtraPrinting;
using GenericUtils;
using Securities.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Utils;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AJM.BusinessLogicLayer
{
    public class JOB_STATUS_BLL
    {
        public static int? SaveBuildingsBulkActivityPlans(BSUHeader_Dto bsuHdr)
        {
            int RowsAffected = 0;
            //BSUContextHdr_Dto cntxHdr = Get_BSUContext(bsuHdr);
            DAL_MGR transSession = DAL_MGR.NewSession;

            try
            {
                int BRF_REVNO = JOB_BLL.MyBLL.DAL.GetJobBrfRevNoFromPhaseBuildingJobCode(bsuHdr.LineItems[0].SourceCode.Substring(0, 8));
                transSession.BeginTrans();                
                foreach (var lineItem in bsuHdr.LineItems)
                {

                   BUILDING bdg = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(lineItem.SourceCode , transSession);
                    var desiredActivityPlan = new ACTIVITYPLAN
                    {
                        SOURCETYPE = lineItem.SourceType,
                        SOURCECODE = lineItem.SourceCode,
                        SOURCEREV = bdg.BUILDINGREVISION,
                        BRF_REVNO = BRF_REVNO,
                        ACTIVITYID = bsuHdr.ActivityId,
                        ACTIVITYACTIONID = bsuHdr.ActivityActionId,
                        ACTIONDATE = lineItem.ActionDate,
                        INITIATINGDEPT = bsuHdr.DeptCode,
                        TARGETSTATUSID = null,
                        CREATEDBY = AppSession.SafeUserName,
                        CREATEDDATE = DateTime.Now,
                        ISACTIVE = true,
                        CurrentState = UtilityClasses.RECORDSTATE.Record_Added
                    };                    
                    ACTIVITYPLAN_BLL.MyBLL.Save(desiredActivityPlan, transSession);                  
                }              
                transSession.Commit();
            }
            catch (Exception ex)
            {
                transSession.Rollback();
                CommonTasks.ShowPopup("Error Occurred" + ex.Message);
            }
            return RowsAffected;
        }
        public static int? SaveBuildingsBulkStatusupdate(BSUHeader_Dto bsuHdr)
        {
            int RowsAffected = 0;
            BSUContextHdr_Dto cntxHdr = Get_BSUContext(bsuHdr);
            DAL_MGR transSession = DAL_MGR.NewSession;

            try
            {
                transSession.BeginTrans();
                foreach (var updLineItem in cntxHdr.UpdatedlineItems)
                {
                    if (updLineItem.DesiredActivityPlan == null)
                        throw new ApplicationException("Desired Activity Plan is null, Source : " + updLineItem.SourceCode);
                    ACTIVITYPLAN_BLL.MyBLL.Save(updLineItem.DesiredActivityPlan, transSession);

                    var bdg = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(updLineItem.SourceCode, transSession);
                    bdg.BUILDINGSTATUS = updLineItem.DesiredStatusId;
                    bdg.CurrentState = UtilityClasses.RECORDSTATE.Record_Updated;
                    BUILDING_BLL.MyBLL.Save(bdg, transSession);
                }
                SendAlertEmailNotification(cntxHdr);
                transSession.Commit();
            }
            catch (Exception ex)
            {
                transSession.Rollback();
                CommonTasks.ShowPopup("Error Occurred" + ex.Message);
            }
            return RowsAffected;
        }


        private static void SendAlertEmailNotification(BSUContextHdr_Dto cntxHdr)
        {
            MailMessage msg = BSU_BDG_MailMessageRecipients(cntxHdr.DesiredStatusConfig?.EMAILGROUPID, cntxHdr.SourceCode);

            List<BSU_BDG_EmailRow_Dto> emailAlertRows = GetEmailTemplateRows(cntxHdr);
            var htmlEmailBody = EmailTemplateHelper.Build_BSU_BDG_EmailBody(cntxHdr.SourceCode, emailAlertRows
                   , AppSession.SafeUserName,
                    AppSession.SafeEmail);

            msg.Subject = "AJM - " + cntxHdr.SourceCode + " - Status Updated";
            msg.Body = htmlEmailBody;
            msg.IsBodyHtml = true;
            EmailSender.SendEmail(msg);
        }
        public static MailMessage BSU_BDG_MailMessageRecipients(int? EmailGroupId, string JobCode)
        {
            List<EMAILGROUPPARTICIPANT> members = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(EmailGroupId);
            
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

            //string jobCode = buildingCode.Substring(0, buildingCode.LastIndexOf("-"));
            bool jobCodeIsValid = Regex.IsMatch(
                            JobCode,
                            @"^[A-Z]{2}-[A-Z]\d{4}$",
                            RegexOptions.IgnoreCase
                        );
            if (jobCodeIsValid)
            {
                string pmdEngEmail = EMPLOOKUP_BLL.MyBLL.GetPMEngEmail(JobCode);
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
        private static List<BSU_BDG_EmailRow_Dto> GetEmailTemplateRows(BSUContextHdr_Dto cntxHdr)
        {
            List<STATUSCONFIG> stsConfigList = STATUSCONFIG_BLL.MyBLL.Select_AllActiveStatuses();

            List<BSU_BDG_EmailRow_Dto> emailAlertRows = new List<BSU_BDG_EmailRow_Dto>();

            foreach (BSUContextDtls_Dto ctxDtl in cntxHdr.UpdatedlineItems)
            {
                BSU_BDG_EmailRow_Dto row = new BSU_BDG_EmailRow_Dto();
                row.BuildingCode = ctxDtl.SourceCode;
                row.EarlierStatus = ctxDtl.ExistingStatusCode;
                row.CurrentStatus = ctxDtl.DesiredStatusCode;

                var apLast = ctxDtl.CurrentActivityPlan ?? ctxDtl.PreviousActivityPlan;
                switch (row.EarlierStatus)
                {
                    case "AIP" or "EIP":

                        row.ScheduledDate = apLast?.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        row.CompletedDate = "";
                        break;
                    case "AIC" or "EIC" or "OFA":
                        row.CompletedDate = apLast?.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        break;
                    case "CAN" or "AOH" or "DOH" or "FOH" or "SOH":
                        row.ScheduledDate = "";
                        row.CompletedDate = "";
                        break;

                }

                switch (row.CurrentStatus)
                {
                    case "AIP" or "EIP":
                        row.ScheduledDate = ctxDtl.DesiredActivityPlan?.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        row.CompletedDate = "";
                        break;
                    case "AIC" or "EIC" or "OFA":
                        row.CompletedDate = ctxDtl.DesiredActivityPlan?.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        break;
                    case "CAN" or "AOH" or "DOH" or "FOH" or "SOH":
                        row.ScheduledDate = "";
                        row.CompletedDate = "";
                        break;
                }

                row.UpdatedDate = DateTime.Now.ToString("dd/MMM/yyyy hh:mm:ss");
                row.HighlightRed = true;
                emailAlertRows.Add(row);
            }

            foreach (BSUContextDtls_Dto ctxDtl in cntxHdr.UnchangedlineItems)
            {
                BSU_BDG_EmailRow_Dto row = new BSU_BDG_EmailRow_Dto();
                row.BuildingCode = ctxDtl.SourceCode;
                row.EarlierStatus = ctxDtl.PreviousStatusCode;
                row.CurrentStatus = ctxDtl.ExistingStatusCode;

                var apLast = ctxDtl.PreviousActivityPlan ?? ctxDtl.CurrentActivityPlan;
                switch (row.EarlierStatus)
                {
                    case "AIP" or "EIP":
                        row.ScheduledDate = apLast?.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        row.CompletedDate = "";
                        break;
                    case "AIC" or "EIC" or "OFA":
                        row.CompletedDate = apLast?.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        break;                  
                    case "CAN" or "AOH" or "DOH" or "FOH" or "SOH":
                        row.ScheduledDate = "";
                        row.CompletedDate = "";
                        break;
                }                

                switch (row.CurrentStatus)
                {
                    case "AIP" or "EIP":
                        row.ScheduledDate = ctxDtl.CurrentActivityPlan.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        row.CompletedDate = "";
                        break;
                    case "AIC" or "EIC" or "OFA":
                        row.CompletedDate = ctxDtl.CurrentActivityPlan?.ACTIONDATE?.ToString("dd/MMM/yyyy");
                        break;                   
                    case "CAN" or "AOH" or "DOH" or "FOH" or "SOH":
                        row.ScheduledDate = "";
                        row.CompletedDate = "";
                        break;
                }

                row.UpdatedDate = DateTime.Now.ToString("dd/MMM/yyyy hh:mm:ss");
                row.HighlightRed = false;
                emailAlertRows.Add(row);
            }
            return emailAlertRows;
        }
      
        private static BSUContextHdr_Dto Get_BSUContext(BSUHeader_Dto bsuHdr)
        {
            if (bsuHdr.LineItems.Count <= 0)
                throw new ApplicationException("At least one Line Item should be available in Grid");

            BSUContextHdr_Dto cntxtHdr = new BSUContextHdr_Dto();
            cntxtHdr.SourceType = SourceTypes.Job.ToString();
            cntxtHdr.SourceCode = bsuHdr.LineItems[0].SourceCode.Substring(0, 8);
            cntxtHdr.BRF_Rev = JOB_BLL.MyBLL.DAL.GetJobBrfRevNoFromPhaseBuildingJobCode(cntxtHdr.SourceCode);
            cntxtHdr.DeptCode = bsuHdr.DeptCode;
            if (bsuHdr.LineItems.Count > 0)
            {
                var jobCode = bsuHdr.LineItems[0].SourceCode.Substring(0, 8);
                cntxtHdr.SourceCode = jobCode;
                cntxtHdr.SourceType = SourceTypes.Job.ToString();
            }
            cntxtHdr.DesiredActivityConfig = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(SourceTypes.Building.ToString(),
                                                                       bsuHdr.ActivityId, bsuHdr.ActivityActionId);
            cntxtHdr.DesiredStatusConfig = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(cntxtHdr.DesiredActivityConfig?.SOURCEDESIREDSTATUS);
            List<STATUSCONFIG> stsConfigList = STATUSCONFIG_BLL.MyBLL.Select_AllActiveStatuses();
            foreach (BSUDetails_Dto lineItem in bsuHdr.LineItems)
            {

                BSUContextDtls_Dto ctxDtlItem = new BSUContextDtls_Dto();
                ctxDtlItem.SourceCode = lineItem.SourceCode;
                ctxDtlItem.SourceType = lineItem.SourceType;
                ctxDtlItem.ActionDate = lineItem.ActionDate;

                if (ctxDtlItem.SourceType == SourceTypes.Building.ToString())
                {
                    ctxDtlItem.BUILDING = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(ctxDtlItem.SourceCode);
                    ctxDtlItem.ExistingStatusId = ctxDtlItem.BUILDING.BUILDINGSTATUS;
                    ctxDtlItem.ExistingStatusCode = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.BUILDING.BUILDINGSTATUS)?.STATUSCODE;
                }

                var lastAp = ACTIVITYPLAN_BLL.MyBLL.DAL.GetRecentActivityPlanStatus(ctxDtlItem.SourceCode, 1);
                if (lastAp.TARGETSTATUSID == ctxDtlItem.ExistingStatusId)
                {
                    ctxDtlItem.CurrentActivityPlan = lastAp;
                    ctxDtlItem.PreviousActivityPlan = null;
                }
                else
                {
                    ctxDtlItem.CurrentActivityPlan = null;
                    ctxDtlItem.PreviousActivityPlan = lastAp;
                }
                ctxDtlItem.DesiredActivityPlan = new ACTIVITYPLAN
                {
                    SOURCETYPE = lineItem.SourceType,
                    SOURCECODE = lineItem.SourceCode,
                    SOURCEREV = ctxDtlItem.BUILDING?.BUILDINGREVISION,
                    BRF_REVNO = cntxtHdr.BRF_Rev,
                    ACTIVITYID = bsuHdr.ActivityId,
                    ACTIVITYACTIONID = bsuHdr.ActivityActionId,
                    ACTIONDATE = lineItem.ActionDate,
                    INITIATINGDEPT = bsuHdr.DeptCode,
                    TARGETSTATUSID = cntxtHdr.DesiredActivityConfig?.ID,
                    CREATEDBY = AppSession.SafeUserName,
                    CREATEDDATE = DateTime.Now,
                    ISACTIVE = true,
                    CurrentState = UtilityClasses.RECORDSTATE.Record_Added
                };
                //ctxDtlItem.DesiredActivityPlan.TARGETSTATUSID = cntxtHdr.DesiredStatusConfig?.ID;
                ctxDtlItem.DesiredStatusId = cntxtHdr.DesiredStatusConfig.ID;
                ctxDtlItem.DesiredStatusCode = cntxtHdr.DesiredStatusConfig.STATUSCODE;

                ctxDtlItem.IsHighlighted = true;
                cntxtHdr.UpdatedlineItems.Add(ctxDtlItem);
            }
            var allBuildings = BUILDING_BLL.MyBLL.DAL.SelectByFK_JobCode(cntxtHdr.SourceCode);
            var unchangedBuildings = allBuildings.ExceptBy(
                                            cntxtHdr.UpdatedlineItems.Select(u => u.BUILDING.BUILDINGCODE),
                                            b => b.BUILDINGCODE
                                     ).ToList();
            foreach (BUILDING bdg in unchangedBuildings)
            {
                BSUContextDtls_Dto ctxDtlItem = new BSUContextDtls_Dto();
                ctxDtlItem.SourceCode = bdg.BUILDINGCODE;
                ctxDtlItem.SourceType = SourceTypes.Building.ToString();

                if (ctxDtlItem.SourceType == SourceTypes.Building.ToString())
                {
                    ctxDtlItem.BUILDING = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(ctxDtlItem.SourceCode);
                    ctxDtlItem.ExistingStatusId = ctxDtlItem.BUILDING.BUILDINGSTATUS;
                    ctxDtlItem.ExistingStatusCode = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.BUILDING.BUILDINGSTATUS)?.STATUSCODE;
                }

                var lastAp = ACTIVITYPLAN_BLL.MyBLL.DAL.GetRecentActivityPlanStatus(ctxDtlItem.SourceCode, 1);
                if (lastAp.TARGETSTATUSID == ctxDtlItem.ExistingStatusId)
                {
                    ctxDtlItem.CurrentActivityPlan = lastAp;
                    ctxDtlItem.PreviousActivityPlan = ACTIVITYPLAN_BLL.MyBLL.DAL.GetRecentActivityPlanStatus(ctxDtlItem.SourceCode, 2);
                    if (ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID != null)
                    {
                        ctxDtlItem.PreviousStatusId = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.ID;
                        ctxDtlItem.PreviousStatusCode = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.STATUSCODE;
                    }
                }
                else
                {
                    ctxDtlItem.CurrentActivityPlan = null;
                    ctxDtlItem.PreviousActivityPlan = lastAp;
                    if (ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID != null)
                    {
                        ctxDtlItem.PreviousStatusId = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.ID;
                        ctxDtlItem.PreviousStatusCode = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.STATUSCODE;
                    }
                }
                ctxDtlItem.IsHighlighted = false;
                cntxtHdr.UnchangedlineItems.Add(ctxDtlItem);
            }
            return cntxtHdr;
        }

        //public static int? SaveBulkBuildingActivityPlans(
        //    List<SrcActivityPlan_Dto> activityPlans,
        //    List<string> buildings)
        //{
        //    if (activityPlans == null || !activityPlans.Any()) return 0;

        //    DAL_MGR session = DAL_MGR.NewSession;
        //    session.BeginTrans();

        //    try
        //    {
        //        var rows = new List<BulkStatusChangeEmailRow_Dto>();
        //        int? rowsAffected = 0;

        //        // 1. Process Updates
        //        foreach (var dto in activityPlans)
        //        {
        //            // Call your existing logic for saving
        //            rowsAffected += ACTIVITYPLAN_BLL.MyBLL.SaveJustAtivityPlans2(new List<SrcActivityPlan_Dto> { dto }, buildings);

        //            // 2. Build row for the email (Map your ActivityPlan/Building data here)
        //            rows.Add(MapToRow(dto.ActivityPlan, true));
        //        }

        //        // 3. Add non-changed buildings to the report (to show full building state)
        //        var allBuildings = BUILDING_BLL.MyBLL.DAL.SelectByFK_JobCode(buildings[0]);
        //        foreach (var bldg in allBuildings.Where(b => !buildings.Contains(b.BUILDINGCODE)))
        //        {
        //            rows.Add(MapToRow(null, false, bldg));
        //        }

        //        // 4. Send Email via new Helper method
        //        string html = BulkEmailStatusHelpers.BuildBulkStatusChangeEmailBody(
        //            "Job Alert", "Building", rows, AppSession.SafeUserName, AppSession.SafeEmail);

        //        // ... Send Email ...
        //        session.Commit();
        //        return rowsAffected;
        //    }
        //    catch { session.Rollback(); throw; }
        //}

        //private static BulkStatusChangeEmailRow_Dto MapToRow(ACTIVITYPLAN plan, bool isChanged, BUILDING bldg = null)
        //{
        //    return new BulkStatusChangeEmailRow_Dto { /* Mapping logic */ };
        //}
    }
}