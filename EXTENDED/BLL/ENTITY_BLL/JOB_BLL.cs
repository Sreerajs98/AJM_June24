/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.Utils;
using Securities.BLL;

namespace  AJM.BusinessLogicLayer
{   
    public partial class JOB_BLL 
    {
        public string GetNextJobCode(string AreaPrefix, string JobPrefix)
        {
           int? lastUsedJobNo = DAL.GetLastUsedJobNumber(JobPrefix);

           int? NextJobNo = lastUsedJobNo + 1;
           bool IsReserved = false;

           do
           {
               IsReserved = JOBNORESERVATION_BLL.MyBLL.DAL.IsJobNumberReserved(JobPrefix, NextJobNo);
               if (IsReserved)
               {
                   NextJobNo += 1;
               }
           } while (IsReserved);

           string nextJobCode =  DAL.GetNextJobCode(AreaPrefix, JobPrefix, NextJobNo);
           return nextJobCode;
        }
        public JOB Create_PMD_JOB(JOB job)
        {
            int RowsAffected = 0;
            DAL_MGR transSession = DAL_MGR.NewSession;
            try
            {             

                transSession.BeginTrans();

                job.CurrentState = RECORDSTATE.Record_Added;
                RowsAffected += JOB_BLL.MyBLL.Save(job, transSession);
                //job = JOB_BLL.MyBLL.DAL.SelectBy_PK(job.ID, transSession);
                
                var inquiry = INQUIRY_BLL.MyBLL.DAL.SelectBy_PK(job.HOQID,transSession);
                if (!string.IsNullOrEmpty(inquiry.CONVERTEDTOJOBCODE))
                    throw new ApplicationException("Inquiry is Already Converted to job " + inquiry.CONVERTEDTOJOBCODE);
                inquiry.INQUIRYSTATUS = Quote_Statuses.Confirmed.ToString();
                inquiry.CurrentState = RECORDSTATE.Record_Updated;
                inquiry.CONVERTEDTOJOBCODE = job.JOBCODE;
                RowsAffected += INQUIRY_BLL.MyBLL.Save(inquiry, transSession);

                var engJobDetail = Generate_EngJobDetails(job.JOBCODE);                
                RowsAffected += JOBENGINFO_BLL.MyBLL.Save(engJobDetail, transSession);

                var ppdJobDetail = Generate_PPDJobDetails(job.JOBCODE);
                RowsAffected += JOBPPDINFO_BLL.MyBLL.Save(ppdJobDetail, transSession);

                var finJobDetail = Generate_FinJobDetails(job.JOBCODE);
                RowsAffected += JOBFININFO_BLL.MyBLL.Save(finJobDetail, transSession);

                var shpJobDetail = Generate_ShpJobDetails(job.JOBCODE);
                RowsAffected += JOBSHPINFO_BLL.MyBLL.Save(shpJobDetail, transSession);

                transSession.Commit();

            }
            catch(Exception ee)
            {
                transSession.Rollback();
                throw ee;
            }

            var savedJob = JOB_BLL.MyBLL.DAL.SelectBy_PK(job.ID);
            return savedJob;
        }

        private static JOBENGINFO Generate_EngJobDetails(string JobCode)
        {
            JOBENGINFO engJob = new JOBENGINFO();
            engJob.JOBCODE = JobCode;
            engJob.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;;
            engJob.CREATEDDATE = DateTime.Now;
            engJob.ISACTIVE = true;
            engJob.CurrentState = RECORDSTATE.Record_Added;
            return engJob;
        }
        private static JOBPPDINFO Generate_PPDJobDetails(string JobCode)
        {
            JOBPPDINFO ppdJob = new JOBPPDINFO();
            ppdJob.JOBCODE = JobCode;
            ppdJob.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;;
            ppdJob.CREATEDDATE = DateTime.Now;
            ppdJob.ISACTIVE = true;
            ppdJob.CurrentState = RECORDSTATE.Record_Added;
            return ppdJob;
        }
        private static JOBFININFO Generate_FinJobDetails(string JobCode)
        {
            JOBFININFO finJob = new JOBFININFO();
            finJob.JOBCODE = JobCode;
            finJob.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;;
            finJob.CREATEDDATE = DateTime.Now;
            finJob.ISACTIVE = true;
            finJob.CurrentState = RECORDSTATE.Record_Added;
            return finJob;
        }
    
        private static JOBSHPINFO Generate_ShpJobDetails(string JobCode)
        {
            JOBSHPINFO shpJob = new JOBSHPINFO();
            shpJob.JOBCODE = JobCode;
            shpJob.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            shpJob.CREATEDDATE = DateTime.Now;
            shpJob.ISACTIVE = true;
            shpJob.CurrentState = RECORDSTATE.Record_Added;
            return shpJob;            
        }
             
        public static JOB Generate_NewJob()
        {
            JOB jb = new JOB();           
            jb.JOBPREFIX = "A";           
            jb.JOBENTEREDDATE = DateTime.Now;
            jb.JOBORDERTYPE = "LOI";
            jb.JOBREVISION = 0;
            jb.BRF_REV = 0;
            jb.JOBSTATUS = (int)ActionStatuses.JIE;           
            jb.FREIGHTMODEID = null;
            jb.PROJCURRENCYCODE = "AED";
            jb.PROJCURRENCYRATE = 1;
            jb.ISJOBCODEMANUAL = false;
            jb.CREATEDBY = "Test"; // AppSession.CurrentUser.NAME;
            jb.UPDATEDBY = null;
            jb.CREATEDDATE = DateTime.Now;
            jb.UPDATEDDATE = null;
            jb.ISACTIVE = true;
            return jb;
        }
    }
}