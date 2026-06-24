/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:05 PM
--------------------------------------------------*/
using System;
namespace AJM.Entities.Queries
{	public partial class APPROVALWEIGHTSUMMARY
	{
		public string BUILDINGCODE{ get; set; }
		public string PHASECODE{ get; set; }
		public int? PHASEREVISION { get; set; }
		public decimal? ESTIMATEDWEIGHT{ get; set; }
		public decimal? BOMWEIGHT{ get; set; }
	}
}

