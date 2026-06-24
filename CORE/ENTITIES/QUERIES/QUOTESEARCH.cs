/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:06 PM
--------------------------------------------------*/
using System;
namespace AJM.Entities.Queries
{	public partial class QUOTESEARCH
	{
		public int? ID { get; set; }
		public string HOQCODE{ get; set; }
		public string INQUIRYSTATUS{ get; set; }
		public int? QUOTEREVISION { get; set; }
		public string SALESENGINEER{ get; set; }
		public DateTime? QUOTERECEIVEDDATE{ get; set; }
		public string REVISIONNOTES{ get; set; }
		public string SALESOFFICE{ get; set; }
		public string REGIONALOFFICE{ get; set; }
	}
}

