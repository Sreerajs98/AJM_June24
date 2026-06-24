/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 1/2/2026 4:22:59 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using AJM.Entities.Queries;
using System.Collections.Generic;

namespace AJM.DataAccessLogic.Queries
{
     public partial class MTRENTITY_DAL
     {
        #region "Singleton Implementation"

        private readonly static MTRENTITY_DAL _singletonInstance = new MTRENTITY_DAL();

        private MTRENTITY_DAL()
        {
        }

        public static MTRENTITY_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<MTRENTITY> GetMTRENTITY()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT * FROM MTR_VIEW where JobCode = 'GE-A0563'
  ";  
                return MTRENTITY_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<MTRENTITY> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<MTRENTITY> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<MTRENTITY> _recs = new List<MTRENTITY>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<MTRENTITY> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<MTRENTITY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<MTRENTITY> _recs = new List<MTRENTITY>();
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
        
	public static List<MTRENTITY> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<MTRENTITY> recs = new List<MTRENTITY>();
		MTRENTITY rec ;
		while (rdr.Read())
		{
			rec = new MTRENTITY();
			if(!rdr.IsDBNull(0))
				rec.AREAPREFIX = rdr[0].ToString();
			if(!rdr.IsDBNull(1))
				rec.JOBCODE = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.HOQCODE = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				rec.BUILDINGCODE = rdr[3].ToString();
			if(!rdr.IsDBNull(4))
				rec.CUSTOMER = rdr[4].ToString();
			if(!rdr.IsDBNull(5))
				rec.PROJECTNAME = rdr[5].ToString();
			if(!rdr.IsDBNull(6))
				rec.ALTERNATEPAYERNAME = rdr[6].ToString();
			if(!rdr.IsDBNull(7))
				if(rdr[7].ToString() == "Y" || rdr[7].ToString() == "N" )
					 rec.ISDECLARATIONRECEIVED = (rdr[7].ToString()=="Y")?true:false;
				else
				if(rdr[7].ToString() == "T" || rdr[7].ToString() == "F")
					 rec.ISDECLARATIONRECEIVED = (rdr[7].ToString()=="T")?true:false;
				else
				if(rdr[7].ToString() == "True" || rdr[7].ToString() == "False")
					rec.ISDECLARATIONRECEIVED = bool.Parse(rdr[7].ToString());
			if(!rdr.IsDBNull(8))
				rec.JOBENTEREDDATE= rdr.GetDateTime(8);
			if(!rdr.IsDBNull(9))
				rec.PHASECODE = rdr[9].ToString();
			if(!rdr.IsDBNull(10))
				rec.PHASEDESCRIPTION = rdr[10].ToString();
			if(!rdr.IsDBNull(11))
				rec.PHASESTATUS = rdr[11].ToString();
			if(!rdr.IsDBNull(12))
				rec.FINANCESTATUS = rdr[12].ToString();
			if(!rdr.IsDBNull(13))
				if(!string.IsNullOrEmpty(rdr[13].ToString()))
					 rec.INITIALESTWT = decimal.Parse(rdr[13].ToString());
			if(!rdr.IsDBNull(14))
				if(!string.IsNullOrEmpty(rdr[14].ToString()))
					 rec.FINALESTWT = decimal.Parse(rdr[14].ToString());
			if(!rdr.IsDBNull(15))
				if(!string.IsNullOrEmpty(rdr[15].ToString()))
					 rec.BOMWEIGHT = decimal.Parse(rdr[15].ToString());
			if(!rdr.IsDBNull(16))
				if(!string.IsNullOrEmpty(rdr[16].ToString()))
					 rec.SHIPPEDWEIGHT = decimal.Parse(rdr[16].ToString());
			if(!rdr.IsDBNull(17))
				rec.SALESOFFICE = rdr[17].ToString();
			if(!rdr.IsDBNull(18))
				rec.REGIONALOFFICE = rdr[18].ToString();
			if(!rdr.IsDBNull(19))
				rec.SALESENGINEER = rdr[19].ToString();
			if(!rdr.IsDBNull(20))
				rec.SALESMANAGER = rdr[20].ToString();
			if(!rdr.IsDBNull(21))
				rec.PROJECTENGINEER = rdr[21].ToString();
			if(!rdr.IsDBNull(22))
				rec.JOBORDERTYPE = rdr[22].ToString();
			if(!rdr.IsDBNull(23))
				if(rdr[23].ToString() == "Y" || rdr[23].ToString() == "N" )
					 rec.ISOUTSOURCED = (rdr[23].ToString()=="Y")?true:false;
				else
				if(rdr[23].ToString() == "T" || rdr[23].ToString() == "F")
					 rec.ISOUTSOURCED = (rdr[23].ToString()=="T")?true:false;
				else
				if(rdr[23].ToString() == "True" || rdr[23].ToString() == "False")
					rec.ISOUTSOURCED = bool.Parse(rdr[23].ToString());
			if(!rdr.IsDBNull(24))
				rec.SUBCONTRACTOR = rdr[24].ToString();
			if(!rdr.IsDBNull(25))
				if(!string.IsNullOrEmpty(rdr[25].ToString()))
					 rec.SUBCONTRACTVALUE = decimal.Parse(rdr[25].ToString());
			if(!rdr.IsDBNull(26))
				if(!string.IsNullOrEmpty(rdr[26].ToString()))
					 rec.SUBCONTPAIDFUNCAMOUNT = decimal.Parse(rdr[26].ToString());
			if(!rdr.IsDBNull(27))
				rec.AIP_DATE= rdr.GetDateTime(27);
			if(!rdr.IsDBNull(28))
				rec.OFA_DATE= rdr.GetDateTime(28);
			if(!rdr.IsDBNull(29))
				rec.ENGAPPROVALGROUP = rdr[29].ToString();
			if(!rdr.IsDBNull(30))
				rec.SOD_DATE= rdr.GetDateTime(30);
			if(!rdr.IsDBNull(31))
				rec.RET_DATE= rdr.GetDateTime(31);
			if(!rdr.IsDBNull(32))
				if(rdr[32].ToString() == "Y" || rdr[32].ToString() == "N" )
					 rec.PANALTYAPPLICABLE = (rdr[32].ToString()=="Y")?true:false;
				else
				if(rdr[32].ToString() == "T" || rdr[32].ToString() == "F")
					 rec.PANALTYAPPLICABLE = (rdr[32].ToString()=="T")?true:false;
				else
				if(rdr[32].ToString() == "True" || rdr[32].ToString() == "False")
					rec.PANALTYAPPLICABLE = bool.Parse(rdr[32].ToString());
			if(!rdr.IsDBNull(33))
				if(rdr[33].ToString() == "Y" || rdr[33].ToString() == "N" )
					 rec.INSPECTIONREQUIRED = (rdr[33].ToString()=="Y")?true:false;
				else
				if(rdr[33].ToString() == "T" || rdr[33].ToString() == "F")
					 rec.INSPECTIONREQUIRED = (rdr[33].ToString()=="T")?true:false;
				else
				if(rdr[33].ToString() == "True" || rdr[33].ToString() == "False")
					rec.INSPECTIONREQUIRED = bool.Parse(rdr[33].ToString());
			if(!rdr.IsDBNull(34))
				if(rdr[34].ToString() == "Y" || rdr[34].ToString() == "N" )
					 rec.SPECIALPAINTREQD = (rdr[34].ToString()=="Y")?true:false;
				else
				if(rdr[34].ToString() == "T" || rdr[34].ToString() == "F")
					 rec.SPECIALPAINTREQD = (rdr[34].ToString()=="T")?true:false;
				else
				if(rdr[34].ToString() == "True" || rdr[34].ToString() == "False")
					rec.SPECIALPAINTREQD = bool.Parse(rdr[34].ToString());
			if(!rdr.IsDBNull(35))
				rec.DELIVERYWEEKS = rdr[35].ToString();
			if(!rdr.IsDBNull(36))
				rec.CONTRACTLAPSEDATE= rdr.GetDateTime(36);
			if(!rdr.IsDBNull(37))
				if(rdr[37].ToString() == "Y" || rdr[37].ToString() == "N" )
					 rec.PAYMENTTERM = (rdr[37].ToString()=="Y")?true:false;
				else
				if(rdr[37].ToString() == "T" || rdr[37].ToString() == "F")
					 rec.PAYMENTTERM = (rdr[37].ToString()=="T")?true:false;
				else
				if(rdr[37].ToString() == "True" || rdr[37].ToString() == "False")
					rec.PAYMENTTERM = bool.Parse(rdr[37].ToString());
			if(!rdr.IsDBNull(38))
				rec.LC_RECEIVEDDATE= rdr.GetDateTime(38);
			if(!rdr.IsDBNull(39))
				rec.LC_AMENDEDDATE= rdr.GetDateTime(39);
			if(!rdr.IsDBNull(40))
				rec.LASTSHIPMENTDATE= rdr.GetDateTime(40);
			if(!rdr.IsDBNull(41))
				rec.PC_REQUESTEDDATE= rdr.GetDateTime(41);
			if(!rdr.IsDBNull(42))
				rec.PC_GIVENDATE= rdr.GetDateTime(42);
			if(!rdr.IsDBNull(43))
				rec.SC_REQUESTEDDATE= rdr.GetDateTime(43);
			if(!rdr.IsDBNull(44))
				rec.SC_GIVENDATE= rdr.GetDateTime(44);
			if(!rdr.IsDBNull(45))
				rec.STEELCOLOR = rdr[45].ToString();
			if(!rdr.IsDBNull(46))
				rec.SHEETCOLOR = rdr[46].ToString();
			if(!rdr.IsDBNull(47))
				rec.SHOPDWGSCHDATE= rdr.GetDateTime(47);
			if(!rdr.IsDBNull(48))
				rec.SHOPDWGACTDATE= rdr.GetDateTime(48);
			if(!rdr.IsDBNull(49))
				if(rdr[49].ToString() == "Y" || rdr[49].ToString() == "N" )
					 rec.ERRECTIONSCHDATE = (rdr[49].ToString()=="Y")?true:false;
				else
				if(rdr[49].ToString() == "T" || rdr[49].ToString() == "F")
					 rec.ERRECTIONSCHDATE = (rdr[49].ToString()=="T")?true:false;
				else
				if(rdr[49].ToString() == "True" || rdr[49].ToString() == "False")
					rec.ERRECTIONSCHDATE = bool.Parse(rdr[49].ToString());
			if(!rdr.IsDBNull(50))
				if(rdr[50].ToString() == "Y" || rdr[50].ToString() == "N" )
					 rec.ERRECTIONRELDATE = (rdr[50].ToString()=="Y")?true:false;
				else
				if(rdr[50].ToString() == "T" || rdr[50].ToString() == "F")
					 rec.ERRECTIONRELDATE = (rdr[50].ToString()=="T")?true:false;
				else
				if(rdr[50].ToString() == "True" || rdr[50].ToString() == "False")
					rec.ERRECTIONRELDATE = bool.Parse(rdr[50].ToString());
			if(!rdr.IsDBNull(51))
				rec.ENGDETAILINGGROUP = rdr[51].ToString();
			if(!rdr.IsDBNull(52))
				if(!string.IsNullOrEmpty(rdr[52].ToString()))
					rec.BRF_REVNO = int.Parse(rdr[52].ToString());
			if(!rdr.IsDBNull(53))
				rec.REVISIONDATE= rdr.GetDateTime(53);
			if(!rdr.IsDBNull(54))
				rec.QUOTERELEASEDDATE= rdr.GetDateTime(54);
			if(!rdr.IsDBNull(55))
				if(!string.IsNullOrEmpty(rdr[55].ToString()))
					 rec.FINALESTWT_REPEATED = decimal.Parse(rdr[55].ToString());
			if(!rdr.IsDBNull(56))
				rec.FABSCHEDDATE= rdr.GetDateTime(56);
			if(!rdr.IsDBNull(57))
				if(rdr[57].ToString() == "Y" || rdr[57].ToString() == "N" )
					 rec.FABSTARTDATE = (rdr[57].ToString()=="Y")?true:false;
				else
				if(rdr[57].ToString() == "T" || rdr[57].ToString() == "F")
					 rec.FABSTARTDATE = (rdr[57].ToString()=="T")?true:false;
				else
				if(rdr[57].ToString() == "True" || rdr[57].ToString() == "False")
					rec.FABSTARTDATE = bool.Parse(rdr[57].ToString());
			if(!rdr.IsDBNull(58))
				rec.FABCOMPDATE= rdr.GetDateTime(58);
			if(!rdr.IsDBNull(59))
				rec.SHPSCHDATE= rdr.GetDateTime(59);
			if(!rdr.IsDBNull(60))
				if(rdr[60].ToString() == "Y" || rdr[60].ToString() == "N" )
					 rec.SHPSTARTDATE = (rdr[60].ToString()=="Y")?true:false;
				else
				if(rdr[60].ToString() == "T" || rdr[60].ToString() == "F")
					 rec.SHPSTARTDATE = (rdr[60].ToString()=="T")?true:false;
				else
				if(rdr[60].ToString() == "True" || rdr[60].ToString() == "False")
					rec.SHPSTARTDATE = bool.Parse(rdr[60].ToString());
			if(!rdr.IsDBNull(61))
				rec.SHPCOMPDATE= rdr.GetDateTime(61);
			if(!rdr.IsDBNull(62))
				if(rdr[62].ToString() == "Y" || rdr[62].ToString() == "N" )
					 rec.ASFREIGHTTERM = (rdr[62].ToString()=="Y")?true:false;
				else
				if(rdr[62].ToString() == "T" || rdr[62].ToString() == "F")
					 rec.ASFREIGHTTERM = (rdr[62].ToString()=="T")?true:false;
				else
				if(rdr[62].ToString() == "True" || rdr[62].ToString() == "False")
					rec.ASFREIGHTTERM = bool.Parse(rdr[62].ToString());
			if(!rdr.IsDBNull(63))
				rec.FABVARIANCEREASON = rdr[63].ToString();
			if(!rdr.IsDBNull(64))
				if(!string.IsNullOrEmpty(rdr[64].ToString()))
					 rec.SUMOFPAYMENTRECEIVED = decimal.Parse(rdr[64].ToString());
			if(!rdr.IsDBNull(65))
				if(rdr[65].ToString() == "Y" || rdr[65].ToString() == "N" )
					 rec.TOTALCYCLEDATE = (rdr[65].ToString()=="Y")?true:false;
				else
				if(rdr[65].ToString() == "T" || rdr[65].ToString() == "F")
					 rec.TOTALCYCLEDATE = (rdr[65].ToString()=="T")?true:false;
				else
				if(rdr[65].ToString() == "True" || rdr[65].ToString() == "False")
					rec.TOTALCYCLEDATE = bool.Parse(rdr[65].ToString());
			if(!rdr.IsDBNull(66))
				rec.REMARKS = rdr[66].ToString();
			if(!rdr.IsDBNull(67))
				rec.CYCLESTARTDATE= rdr.GetDateTime(67);
			if(!rdr.IsDBNull(68))
				rec.CYCLEENDDATE= rdr.GetDateTime(68);
			if(!rdr.IsDBNull(69))
				if(!string.IsNullOrEmpty(rdr[69].ToString()))
					rec.JOBREVISION = int.Parse(rdr[69].ToString());
			if(!rdr.IsDBNull(70))
				if(!string.IsNullOrEmpty(rdr[70].ToString()))
					rec.HOQID = int.Parse(rdr[70].ToString());
			if(!rdr.IsDBNull(71))
				rec.PROJECTTYPE = rdr[71].ToString();
			if(!rdr.IsDBNull(72))
				rec.SUBCONTCURRENCY = rdr[72].ToString();
			if(!rdr.IsDBNull(73))
				if(!string.IsNullOrEmpty(rdr[73].ToString()))
					 rec.SUBCONTCURRENCYRATE = decimal.Parse(rdr[73].ToString());
			if(!rdr.IsDBNull(74))
				if(!string.IsNullOrEmpty(rdr[74].ToString()))
					 rec.SUBCONTFUNCTIONALVALUE = decimal.Parse(rdr[74].ToString());
			if(!rdr.IsDBNull(75))
				rec.APD_SCHSTARTDATE= rdr.GetDateTime(75);
			if(!rdr.IsDBNull(76))
				rec.APD_ACTRELDATE= rdr.GetDateTime(76);
			if(!rdr.IsDBNull(77))
				if(!string.IsNullOrEmpty(rdr[77].ToString()))
					rec.APPROVALENGGROUPID = int.Parse(rdr[77].ToString());
			if(!rdr.IsDBNull(78))
				rec.ERD_SCHSTARTDATE= rdr.GetDateTime(78);
			if(!rdr.IsDBNull(79))
				rec.ERD_ACTRELDATE= rdr.GetDateTime(79);
			if(!rdr.IsDBNull(80))
				if(!string.IsNullOrEmpty(rdr[80].ToString()))
					rec.DETAILINGENGGROUPID = int.Parse(rdr[80].ToString());
			if(!rdr.IsDBNull(81))
				rec.JOBFINNOTES = rdr[81].ToString();
			if(!rdr.IsDBNull(82))
				rec.JOBPPDNOTES = rdr[82].ToString();
			if(!rdr.IsDBNull(83))
				rec.JOBSHPNOTES = rdr[83].ToString();
			if(!rdr.IsDBNull(84))
				rec.FREIGHTMODE = rdr[84].ToString();
			if(!rdr.IsDBNull(85))
				rec.SPD_SCHSTARTDATE= rdr.GetDateTime(85);
			if(!rdr.IsDBNull(86))
				rec.SPD_ACTRELDATE= rdr.GetDateTime(86);
			if(!rdr.IsDBNull(87))
				rec.FAB_SCHSTARTDATE= rdr.GetDateTime(87);
			if(!rdr.IsDBNull(88))
				rec.FAB_ACTRELDATE= rdr.GetDateTime(88);
			if(!rdr.IsDBNull(89))
				rec.FAB_COMPSCHDATE= rdr.GetDateTime(89);
			if(!rdr.IsDBNull(90))
				rec.FAB_COMPACTDATE= rdr.GetDateTime(90);
			if(!rdr.IsDBNull(91))
				rec.SHP_SCHSTARTDATE= rdr.GetDateTime(91);
			if(!rdr.IsDBNull(92))
				rec.SHP_ACTUALSTARTDATE= rdr.GetDateTime(92);
			if(!rdr.IsDBNull(93))
				rec.SHP_SCHCOMPDATE= rdr.GetDateTime(93);
			if(!rdr.IsDBNull(94))
				rec.SHP_ACTUALCOMPDATE= rdr.GetDateTime(94);
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	