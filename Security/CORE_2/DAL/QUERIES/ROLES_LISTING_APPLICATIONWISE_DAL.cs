using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{	public partial class ROLES_LISTING_APPLICATIONWISE_DAL
	{
		public static List<ROLES_LISTING_APPLICATIONWISE> Extract_Reader(SqlCommand cmd)
		{
			SqlDataReader rdr = cmd.ExecuteReader();
			List<ROLES_LISTING_APPLICATIONWISE> recs = new List<ROLES_LISTING_APPLICATIONWISE>();
			ROLES_LISTING_APPLICATIONWISE rec ;
			while (rdr.Read())
			{
				rec = new ROLES_LISTING_APPLICATIONWISE();
				if(!rdr.IsDBNull(0))
					rec.ROLENAME = rdr[0].ToString();
				if(!rdr.IsDBNull(1))
					rec.ROLEDESCRIPTION = rdr[1].ToString();
				if(!rdr.IsDBNull(2))
					rec.APPLICATIONNAME = rdr[2].ToString();
				if(!rdr.IsDBNull(3))
					rec.APPLICATIONDESCRIPTION = rdr[3].ToString();
				if(!rdr.IsDBNull(4))
					if(!string.IsNullOrEmpty(rdr[4].ToString()))
						 rec.ROLEID = decimal.Parse(rdr[4].ToString());
				recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
	}
}
	
