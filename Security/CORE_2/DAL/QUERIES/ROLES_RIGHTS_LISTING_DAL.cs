using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{	public partial class ROLES_RIGHTS_LISTING_DAL
	{
		public static List<ROLES_RIGHTS_LISTING> Extract_Reader(SqlCommand cmd)
		{
			SqlDataReader rdr = cmd.ExecuteReader();
			List<ROLES_RIGHTS_LISTING> recs = new List<ROLES_RIGHTS_LISTING>();
			ROLES_RIGHTS_LISTING rec ;
			while (rdr.Read())
			{
				rec = new ROLES_RIGHTS_LISTING();
				if(!rdr.IsDBNull(0))
					rec.ROLE = rdr[0].ToString();
				if(!rdr.IsDBNull(1))
					rec.FORMNAME = rdr[1].ToString();
				if(!rdr.IsDBNull(2))
					rec.REVOKED_CONTROL_NAME = rdr[2].ToString();
				if(!rdr.IsDBNull(3))
					rec.ASSIGNEDDATE= rdr.GetDateTime(3);
				if(!rdr.IsDBNull(4))
					rec.ISACTIVE = (rdr[4].ToString()=="T")?true:false;
				if(!rdr.IsDBNull(5))
					rec.REMARKS = rdr[5].ToString();
				if(!rdr.IsDBNull(6))
					if(!string.IsNullOrEmpty(rdr[6].ToString()))
						 rec.ID = int.Parse(rdr[6].ToString());
				recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
	}
}
	
