/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 6/15/2026 6:27:20 PM
--------------------------------------------------*/
using System;
namespace AJM.Entities.Queries
{	public partial class QUOTEPIVOT
	{
		public int? INQUIRYID { get; set; }
		public string COUNTRYNAME{ get; set; }
		public string EMPLOYEENAME{ get; set; }
		public string AREAPREFIX{ get; set; }
		public int? QUOTEYEAR { get; set; }
		public int? HOQ_NUMBER { get; set; }
		public string HOQCODE{ get; set; }
		public int? QUOTEREVISION { get; set; }
		public DateTime? QUOTERECEIVEDDATE{ get; set; }
		public int? SALESMANAGERID { get; set; }
		public int? SALEENGINEERID { get; set; }
		public int? ESTENGINEERID { get; set; }
		public DateTime? QUOTERELEASEDDATE{ get; set; }
		public string INQUIRYTYPE{ get; set; }
		public string INQUIRYSTATUS{ get; set; }
		public string CONVERTEDTOJOBCODE{ get; set; }
	}
}

