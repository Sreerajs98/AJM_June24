/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.IO;
using AJM.Utils;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ATTACHMENT_BLL 
    {
        public bool SaveAttachment(ATTACHMENT atchmnt)
        {
            atchmnt.GENERATEDFILENAME = Guid.NewGuid().ToString() + Path.GetExtension(atchmnt.ORIGIONALFILENAME);
            atchmnt.DESTINPATHRELATIVE = Path.Combine(atchmnt.SOURCECODE, atchmnt.SOURCEREV + "-" + atchmnt.DOCTYPENAME);
            DMS_BLL.UploadToDMS(atchmnt.ORIGIONALFILENAME, atchmnt.DESTINPATHRELATIVE, atchmnt.GENERATEDFILENAME);
            atchmnt.CurrentState = RECORDSTATE.Record_Added;
            Save(atchmnt);
            return true;
        }
        public bool SaveAttachmentRevision(ATTACHMENT revisedOne , ATTACHMENT unRevisedOne)
        {
            revisedOne.GENERATEDFILENAME = Guid.NewGuid().ToString() + Path.GetExtension(revisedOne.ORIGIONALFILENAME);
            revisedOne.DESTINPATHRELATIVE = Path.Combine(revisedOne.SOURCECODE, revisedOne.SOURCEREV + "-" + revisedOne.DOCTYPENAME);

            DAL_MGR session = DAL_MGR.NewSession;
            try
            {
                session.BeginTrans();

                DMS_BLL.UploadToDMS(revisedOne.ORIGIONALFILENAME, revisedOne.DESTINPATHRELATIVE, revisedOne.GENERATEDFILENAME);
                revisedOne.CurrentState = RECORDSTATE.Record_Added;
                revisedOne.DOCSTATUS = DOC_Statuses.Added.ToString();
                Save(revisedOne,session);
                unRevisedOne.DOCSTATUS = DOC_Statuses.Obsolete.ToString();
                unRevisedOne.CurrentState = RECORDSTATE.Record_Updated;
                unRevisedOne.ISACTIVE = false;
                Save(unRevisedOne, session);

                session.Commit();
            }
            catch(Exception ee)
            {
                session.Rollback();
                return false;
            }
            return true;
        }
    }
}