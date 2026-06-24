/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:02 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using AJM.Entities.Queries;
using System.Collections.Generic;

namespace AJM.DataAccessLogic.Queries
{
     public partial class MTRREVISED_DAL
     {
        #region "Singleton Implementation"

        private readonly static MTRREVISED_DAL _singletonInstance = new MTRREVISED_DAL();

        private MTRREVISED_DAL()
        {
        }

        public static MTRREVISED_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<MTRREVISED> GetMTRREVISED()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT * FROM MTR_REVISED where JobCode = 'GE-A0563'
  ";  
                return MTRREVISED_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<MTRREVISED> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<MTRREVISED> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<MTRREVISED> _recs = new List<MTRREVISED>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<MTRREVISED> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<MTRREVISED> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<MTRREVISED> _recs = new List<MTRREVISED>();
             try
             {
                 cmd.Connection = session.OpenConnection;
                 cmd.Transaction = session.ActiveTransaction;
                 _recs = Extract_Reader(cmd);
                 if (!(session.IsTransaction))
                 {
                     session.Commit();
                 }
             }
             catch (Exception ee)
             {
                 session.Rollback();
                 session.LogDataAccessErrors(ee);
                 throw ee;
             }
             return _recs;
         }
        
	public static List<MTRREVISED> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<MTRREVISED> recs = new List<MTRREVISED>();
		MTRREVISED rec ;
		while (rdr.Read())
		{
			rec = new MTRREVISED();
			if(!rdr.IsDBNull(0))
				rec.AREAPREFIX = rdr[0].ToString();
			if(!rdr.IsDBNull(1))
				rec.JOBCODEONLY = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.HOQCODE = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				rec.PROJECTENGINEER = rdr[3].ToString();
			if(!rdr.IsDBNull(4))
				rec.SALESENGINEER = rdr[4].ToString();
			if(!rdr.IsDBNull(5))
				rec.CUSTOMER = rdr[5].ToString();
			if(!rdr.IsDBNull(6))
				rec.JOBENTEREDDATE = rdr[6].ToString();
			if(!rdr.IsDBNull(7))
				if(!string.IsNullOrEmpty(rdr[7].ToString()))
					rec.BUILDINGNUMBER = int.Parse(rdr[7].ToString());
			if(!rdr.IsDBNull(8))
				rec.PHASENUMBER = rdr[8].ToString();
			if(!rdr.IsDBNull(9))
				if(!string.IsNullOrEmpty(rdr[9].ToString()))
					 rec.INITIALESTWT = decimal.Parse(rdr[9].ToString());
			if(!rdr.IsDBNull(10))
				if(!string.IsNullOrEmpty(rdr[10].ToString()))
					 rec.FINALESTWT = decimal.Parse(rdr[10].ToString());
			if(!rdr.IsDBNull(11))
				if(!string.IsNullOrEmpty(rdr[11].ToString()))
					 rec.BOMWEIGHT = decimal.Parse(rdr[11].ToString());
			if(!rdr.IsDBNull(12))
				rec.SBOOTHERS = rdr[12].ToString();
			if(!rdr.IsDBNull(13))
				rec.SBOSHEETPR = rdr[13].ToString();
			if(!rdr.IsDBNull(14))
				rec.SBOSHEETETA = rdr[14].ToString();
			if(!rdr.IsDBNull(15))
				rec.PHASESTATUS = rdr[15].ToString();
			if(!rdr.IsDBNull(16))
				rec.JOBORDERTYPE = rdr[16].ToString();
			if(!rdr.IsDBNull(17))
				rec.FINANCESTATUS = rdr[17].ToString();
			if(!rdr.IsDBNull(18))
				rec.APPENGGGP = rdr[18].ToString();
			if(!rdr.IsDBNull(19))
				rec.APPDRGSCHEDDT = rdr[19].ToString();
			if(!rdr.IsDBNull(20))
				rec.APPDRGSTARTDT = rdr[20].ToString();
			if(!rdr.IsDBNull(21))
				rec.APPDRGRELEASEDT = rdr[21].ToString();
			if(!rdr.IsDBNull(22))
				rec.DATEAPPDWGGIVENTOSALES = rdr[22].ToString();
			if(!rdr.IsDBNull(23))
				rec.RADRECDDT = rdr[23].ToString();
			if(!rdr.IsDBNull(24))
				if(!string.IsNullOrEmpty(rdr[24].ToString()))
					rec.BRF_REV = int.Parse(rdr[24].ToString());
			if(!rdr.IsDBNull(25))
				rec.BRF_DATE = rdr[25].ToString();
			if(!rdr.IsDBNull(26))
				rec.STEELCOLOR = rdr[26].ToString();
			if(!rdr.IsDBNull(27))
				rec.SHEETCOLOR = rdr[27].ToString();
			if(!rdr.IsDBNull(28))
				rec.DTLENGGGRP = rdr[28].ToString();
			if(!rdr.IsDBNull(29))
				rec.SHOPDRGSCHEDDT = rdr[29].ToString();
			if(!rdr.IsDBNull(30))
				rec.SHOPDRGSTARTDT = rdr[30].ToString();
			if(!rdr.IsDBNull(31))
				rec.SHOPDRGRELEASEDT = rdr[31].ToString();
			if(!rdr.IsDBNull(32))
				rec.ERECDRGSCHEDDT = rdr[32].ToString();
			if(!rdr.IsDBNull(33))
				rec.ERECDRGSTARTDT = rdr[33].ToString();
			if(!rdr.IsDBNull(34))
				rec.ERECDRGRELEASEDT = rdr[34].ToString();
			if(!rdr.IsDBNull(35))
				rec.ERECDRGGIVENTOSALESDATE = rdr[35].ToString();
			if(!rdr.IsDBNull(36))
				rec.PANALTYNOTES = rdr[36].ToString();
			if(!rdr.IsDBNull(37))
				rec.INSPECTIONNOTES = rdr[37].ToString();
			if(!rdr.IsDBNull(38))
				rec.SPECIALPAINTNOTES = rdr[38].ToString();
			if(!rdr.IsDBNull(39))
				rec.DELIVERYWEEKS = rdr[39].ToString();
			if(!rdr.IsDBNull(40))
				rec.CONTRACTLAPSEDATE = rdr[40].ToString();
			if(!rdr.IsDBNull(41))
				rec.PAYMENTTERM = rdr[41].ToString();
			if(!rdr.IsDBNull(42))
				if(!string.IsNullOrEmpty(rdr[42].ToString()))
					 rec.PAYRECVDPERCENTAGE = decimal.Parse(rdr[42].ToString());
			if(!rdr.IsDBNull(43))
				rec.LC_RECEIVEDDATE = rdr[43].ToString();
			if(!rdr.IsDBNull(44))
				rec.LC_AMENDEDDATE = rdr[44].ToString();
			if(!rdr.IsDBNull(45))
				rec.LDSASPERLC = rdr[45].ToString();
			if(!rdr.IsDBNull(46))
				rec.PC_REQUESTEDDATE = rdr[46].ToString();
			if(!rdr.IsDBNull(47))
				rec.PC_GIVENDATE = rdr[47].ToString();
			if(!rdr.IsDBNull(48))
				rec.SC_REQUESTEDDATE = rdr[48].ToString();
			if(!rdr.IsDBNull(49))
				rec.SC_GIVENDATE = rdr[49].ToString();
			if(!rdr.IsDBNull(50))
				rec.FABSCHEDDATE = rdr[50].ToString();
			if(!rdr.IsDBNull(51))
				rec.FABSTARTDATE = rdr[51].ToString();
			if(!rdr.IsDBNull(52))
				rec.FABRELEASEDATE = rdr[52].ToString();
			if(!rdr.IsDBNull(53))
				rec.SHPSCHEDDATE = rdr[53].ToString();
			if(!rdr.IsDBNull(54))
				rec.SHPSTARTDATE = rdr[54].ToString();
			if(!rdr.IsDBNull(55))
				rec.SHPRELEASEDATE = rdr[55].ToString();
			if(!rdr.IsDBNull(56))
				rec.FREIGHTMODE = rdr[56].ToString();
			if(!rdr.IsDBNull(57))
				rec.JOBCODE = rdr[57].ToString();
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	