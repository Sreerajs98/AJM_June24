/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:03 PM
--------------------------------------------------*/
using System;
namespace AJM.Entities.Queries
{	public partial class SUBCONTPAYMENTSUMMARY
	{
		public string PHASECODE{ get; set; }
		public string SUBCONTRACTORNAME{ get; set; }
		public string SUBCONTCURRENCY{ get; set; }
		public decimal? SUBCONTCURRENCYRATE{ get; set; }
		public decimal? SUBCONTRACTVALUE{ get; set; }
		public decimal? FUNCTIONALVALUE{ get; set; }
		public decimal? PAIDAMOUNT{ get; set; }
		public int? SUBCONTRACTORID { get; set; }
	}
}

