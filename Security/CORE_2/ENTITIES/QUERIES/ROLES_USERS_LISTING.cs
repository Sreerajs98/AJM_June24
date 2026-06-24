using System;
namespace Securities.Entities.Queries
{	public partial class ROLES_USERS_LISTING
	{
		public string ROLE{ get; set; }
		public string USERNAME{ get; set; }
		public DateTime? ASSIGNEDDATE{ get; set; }
		public bool ISACTIVE{ get; set; }
		public string REMARKS{ get; set; }
		public int? ID{ get; set; }
	}
}


