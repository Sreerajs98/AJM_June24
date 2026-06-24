/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Utils;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class INQUIRY_BLL 
    {
        public int SaveQuotation(INQUIRY qt)
        {
            int RowsAffected = 0;
            return RowsAffected;
        }

        public bool ReviseInquiry(INQUIRY inquiry)
        {
            inquiry.INQUIRYSTATUS = Quote_Statuses.Revised.ToString();
            inquiry.ISACTIVE = false;

            INQUIRY revisedInq = new INQUIRY();
            revisedInq = inquiry.GetClone();
            revisedInq.INQUIRYSTATUS = Quote_Statuses.UnConfirmed.ToString();
            int nextRev = INQUIRY_BLL.MyBLL.DAL.GetNextInquiryRevision(int.Parse(inquiry.HOQ_NUMBER.ToString()), int.Parse(inquiry.QUOTEYEAR.ToString()));
            revisedInq.QUOTEREVISION = nextRev;
            if (string.IsNullOrEmpty(revisedInq.CONVERTEDTOJOBCODE))
                revisedInq.CONVERTEDTOJOBCODE = null;
            revisedInq.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            revisedInq.UPDATEDBY = null;
            revisedInq.CREATEDDATE = DateTime.Now;
            revisedInq.UPDATEDDATE = null;
            revisedInq.ISACTIVE = true;

            //revisedInq.AREAPREFIX = inquiry.AREAPREFIX;
            //revisedInq.HOQ_NUMBER = inquiry.HOQ_NUMBER;
            //revisedInq.HOQCODE = inquiry.HOQCODE;
            
            //revisedInq.SALESENGINEER = inquiry.SALESENGINEER;
            //revisedInq.SALESOFFICE = inquiry.SALESOFFICE;
            //revisedInq.REGIONALOFFICE = inquiry.REGIONALOFFICE;
            //revisedInq.QUOTEDATE = inquiry.QUOTEDATE;
            //revisedInq.FINALESTDATE = inquiry.FINALESTDATE;
            //revisedInq.ESTIMATIONNOTES = inquiry.ESTIMATIONNOTES;


            int RowsAffected = SaveInquiryRevision(inquiry, revisedInq);
            return RowsAffected>0;
          
        }

        private int SaveInquiryRevision(INQUIRY currentInq , INQUIRY revisedInq)
        {
            int RowsAffected = 0;
            DAL_MGR session = DAL_MGR.NewSession;
            try
            {
                session.BeginTrans();
                currentInq.CurrentState = RECORDSTATE.Record_Updated;
                revisedInq.CurrentState = RECORDSTATE.Record_Added;
                RowsAffected += INQUIRY_BLL.MyBLL.Save(currentInq,session);
                RowsAffected += INQUIRY_BLL.MyBLL.Save(revisedInq, session);                
                session.Commit();
            }
            catch (Exception ee)
            {
                RowsAffected = 0;
                session.Rollback();
                throw ee;
            }
            return RowsAffected;
        }

        public List<INQUIRY> Select_UnConfirmedActiveInquiries()
        {
            return DAL.Get_StatusBasedInquiries(Quote_Statuses.UnConfirmed.ToString());
        }

        public List<INQUIRY> Get_ConfirmedActiveInquiries()
        {
            return DAL.Get_StatusBasedInquiries(Quote_Statuses.Confirmed.ToString());
        }
                   
    }
}