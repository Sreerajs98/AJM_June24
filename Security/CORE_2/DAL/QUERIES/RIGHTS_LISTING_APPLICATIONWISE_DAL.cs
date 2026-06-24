using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{	public partial class RIGHTS_LISTING_APPLICATIONWISE_DAL
	{
		public static List<RIGHTS_LISTING_APPLICATIONWISE> Extract_Reader(SqlCommand cmd)
		{
			SqlDataReader rdr = cmd.ExecuteReader();
			List<RIGHTS_LISTING_APPLICATIONWISE> recs = new List<RIGHTS_LISTING_APPLICATIONWISE>();
			RIGHTS_LISTING_APPLICATIONWISE rec ;
			while (rdr.Read())
			{
				rec = new RIGHTS_LISTING_APPLICATIONWISE();
				if(!rdr.IsDBNull(0))
					rec.FORMNAME = rdr[0].ToString();
				if(!rdr.IsDBNull(1))
					rec.CONTROLTYPE = rdr[1].ToString();
				if(!rdr.IsDBNull(2))
					rec.CONTROLNAME = rdr[2].ToString();
				if(!rdr.IsDBNull(3))
					rec.APPLICATIONNAME = rdr[3].ToString();
				if(!rdr.IsDBNull(4))
					rec.APPLICATIONDESCRIPTION = rdr[4].ToString();
				if(!rdr.IsDBNull(5))
					if(!string.IsNullOrEmpty(rdr[5].ToString()))
						 rec.RIGHTID = decimal.Parse(rdr[5].ToString());
				recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
	}
}
	
