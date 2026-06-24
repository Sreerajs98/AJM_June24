using System;
namespace Securities.Entities.Queries
{	public partial class ROLES_RIGHTS_LISTING
	{
		public string ROLE{ get; set; }
		public string FORMNAME{ get; set; }
		public string REVOKED_CONTROL_NAME{ get; set; }
		public DateTime? ASSIGNEDDATE{ get; set; }
		public bool ISACTIVE{ get; set; }
		public string REMARKS{ get; set; }
		public int? ID{ get; set; }
	}
}


