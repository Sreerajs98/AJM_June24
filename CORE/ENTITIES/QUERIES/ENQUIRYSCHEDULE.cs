/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:03 PM
--------------------------------------------------*/
using System;
namespace AJM.Entities.Queries
{	public partial class ENQUIRYSCHEDULE
	{
		public string DESIGNENGINEER{ get; set; }
		public string HOQCODE{ get; set; }
		public string COUNTRYCODE{ get; set; }
		public string NUMBEROFBUILDINGS{ get; set; }
		public int? QUOTEREVISION { get; set; }
		public string SALESMANAGER{ get; set; }
		public string SALESENGINEER{ get; set; }
		public DateTime? QUOTERECEIVEDDATE{ get; set; }
		public int? NOOFDAYS { get; set; }
		public DateTime? QUOTESCHEDULEDDATE{ get; set; }
		public string PROGRESSSTATUS{ get; set; }
		public DateTime? QUOTERELEASEDDATE{ get; set; }
		public string ESTIMATIONNOTES{ get; set; }
		public string CONVERTEDTOJOBCODE{ get; set; }
	}
}

