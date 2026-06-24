using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{	public partial class ROLES_USERS_LISTING_DAL
	{
		public static List<ROLES_USERS_LISTING> Extract_Reader(SqlCommand cmd)
		{
			SqlDataReader rdr = cmd.ExecuteReader();
			List<ROLES_USERS_LISTING> recs = new List<ROLES_USERS_LISTING>();
			ROLES_USERS_LISTING rec ;
			while (rdr.Read())
			{
				rec = new ROLES_USERS_LISTING();
				if(!rdr.IsDBNull(0))
					rec.ROLE = rdr[0].ToString();
				if(!rdr.IsDBNull(1))
					rec.USERNAME = rdr[1].ToString();
				if(!rdr.IsDBNull(2))
					rec.ASSIGNEDDATE= rdr.GetDateTime(2);
				if(!rdr.IsDBNull(3))
					rec.ISACTIVE = (rdr[3].ToString()=="T")?true:false;
				if(!rdr.IsDBNull(4))
					rec.REMARKS = rdr[4].ToString();
				if(!rdr.IsDBNull(5))
					if(!string.IsNullOrEmpty(rdr[5].ToString()))
						 rec.ID = int.Parse(rdr[5].ToString());
				recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
	}
}
	
