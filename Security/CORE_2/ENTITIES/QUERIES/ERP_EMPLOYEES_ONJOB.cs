using System;
namespace Securities.Entities.Queries
{	public partial class ERP_EMPLOYEES_ONJOB
	{
		public string EMP_NAME{ get; set; }
		public string EMPLOYEE_NUMBER{ get; set; }
		public string EMAIL_ADDRESS{ get; set; }
		public string DEPARTMENT{ get; set; }
		public decimal? DEPT_ID{ get; set; }
		public string POSITION{ get; set; }
		public string PHONE_NUMBER{ get; set; }
		public DateTime? EFFECTIVE_START_DATE{ get; set; }
		public DateTime? EFFECTIVE_END_DATE{ get; set; }
		public string EMPLOYEE_PHOTO{ get; set; }
	}
}


