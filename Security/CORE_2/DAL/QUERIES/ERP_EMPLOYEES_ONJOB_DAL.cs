using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{	public partial class ERP_EMPLOYEES_ONJOB_DAL
	{
		public static List<ERP_EMPLOYEES_ONJOB> Extract_Reader(SqlCommand cmd)
		{
			SqlDataReader rdr = cmd.ExecuteReader();
			List<ERP_EMPLOYEES_ONJOB> recs = new List<ERP_EMPLOYEES_ONJOB>();
			ERP_EMPLOYEES_ONJOB rec ;
			while (rdr.Read())
			{
				rec = new ERP_EMPLOYEES_ONJOB();
				if(!rdr.IsDBNull(0))
					rec.EMP_NAME = rdr[0].ToString();
				if(!rdr.IsDBNull(1))
					rec.EMPLOYEE_NUMBER = rdr[1].ToString();
				if(!rdr.IsDBNull(2))
					rec.EMAIL_ADDRESS = rdr[2].ToString();
				if(!rdr.IsDBNull(3))
					rec.DEPARTMENT = rdr[3].ToString();
				if(!rdr.IsDBNull(4))
					if(!string.IsNullOrEmpty(rdr[4].ToString()))
						 rec.DEPT_ID = decimal.Parse(rdr[4].ToString());
				if(!rdr.IsDBNull(5))
					rec.POSITION = rdr[5].ToString();
				if(!rdr.IsDBNull(6))
					rec.PHONE_NUMBER = rdr[6].ToString();
				if(!rdr.IsDBNull(7))
					rec.EFFECTIVE_START_DATE= rdr.GetDateTime(7);
				if(!rdr.IsDBNull(8))
					rec.EFFECTIVE_END_DATE= rdr.GetDateTime(8);
				if(!rdr.IsDBNull(9))
					rec.EMPLOYEE_PHOTO = rdr[9].ToString();
				recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
	}
}
	
