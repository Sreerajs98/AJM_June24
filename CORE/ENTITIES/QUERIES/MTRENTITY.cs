/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 1/2/2026 4:22:56 PM
--------------------------------------------------*/
using System;
namespace AJM.Entities.Queries
{	public partial class MTRENTITY
	{
		public string AREAPREFIX{ get; set; }
		public string JOBCODE{ get; set; }
		public string HOQCODE{ get; set; }
		public string BUILDINGCODE{ get; set; }
		public string CUSTOMER{ get; set; }
		public string PROJECTNAME{ get; set; }
		public string ALTERNATEPAYERNAME{ get; set; }
		public bool ISDECLARATIONRECEIVED{ get; set; }
		public DateTime? JOBENTEREDDATE{ get; set; }
		public string PHASECODE{ get; set; }
		public string PHASEDESCRIPTION{ get; set; }
		public string PHASESTATUS{ get; set; }
		public string FINANCESTATUS{ get; set; }
		public decimal? INITIALESTWT{ get; set; }
		public decimal? FINALESTWT{ get; set; }
		public decimal? BOMWEIGHT{ get; set; }
		public decimal? SHIPPEDWEIGHT{ get; set; }
		public string SALESOFFICE{ get; set; }
		public string REGIONALOFFICE{ get; set; }
		public string SALESENGINEER{ get; set; }
		public string SALESMANAGER{ get; set; }
		public string PROJECTENGINEER{ get; set; }
		public string JOBORDERTYPE{ get; set; }
		public bool ISOUTSOURCED{ get; set; }
		public string SUBCONTRACTOR{ get; set; }
		public decimal? SUBCONTRACTVALUE{ get; set; }
		public decimal? SUBCONTPAIDFUNCAMOUNT{ get; set; }
		public DateTime? AIP_DATE{ get; set; }
		public DateTime? OFA_DATE{ get; set; }
		public string ENGAPPROVALGROUP{ get; set; }
		public DateTime? SOD_DATE{ get; set; }
		public DateTime? RET_DATE{ get; set; }
		public bool PANALTYAPPLICABLE{ get; set; }
		public bool INSPECTIONREQUIRED{ get; set; }
		public bool SPECIALPAINTREQD{ get; set; }
		public string DELIVERYWEEKS{ get; set; }
		public DateTime? CONTRACTLAPSEDATE{ get; set; }
		public bool PAYMENTTERM{ get; set; }
		public DateTime? LC_RECEIVEDDATE{ get; set; }
		public DateTime? LC_AMENDEDDATE{ get; set; }
		public DateTime? LASTSHIPMENTDATE{ get; set; }
		public DateTime? PC_REQUESTEDDATE{ get; set; }
		public DateTime? PC_GIVENDATE{ get; set; }
		public DateTime? SC_REQUESTEDDATE{ get; set; }
		public DateTime? SC_GIVENDATE{ get; set; }
		public string STEELCOLOR{ get; set; }
		public string SHEETCOLOR{ get; set; }
		public DateTime? SHOPDWGSCHDATE{ get; set; }
		public DateTime? SHOPDWGACTDATE{ get; set; }
		public bool ERRECTIONSCHDATE{ get; set; }
		public bool ERRECTIONRELDATE{ get; set; }
		public string ENGDETAILINGGROUP{ get; set; }
		public int? BRF_REVNO { get; set; }
		public DateTime? REVISIONDATE{ get; set; }
		public DateTime? QUOTERELEASEDDATE{ get; set; }
		public decimal? FINALESTWT_REPEATED{ get; set; }
		public DateTime? FABSCHEDDATE{ get; set; }
		public bool FABSTARTDATE{ get; set; }
		public DateTime? FABCOMPDATE{ get; set; }
		public DateTime? SHPSCHDATE{ get; set; }
		public bool SHPSTARTDATE{ get; set; }
		public DateTime? SHPCOMPDATE{ get; set; }
		public bool ASFREIGHTTERM{ get; set; }
		public string FABVARIANCEREASON{ get; set; }
		public decimal? SUMOFPAYMENTRECEIVED{ get; set; }
		public bool TOTALCYCLEDATE{ get; set; }
		public string REMARKS{ get; set; }
		public DateTime? CYCLESTARTDATE{ get; set; }
		public DateTime? CYCLEENDDATE{ get; set; }
		public int? JOBREVISION { get; set; }
		public int? HOQID { get; set; }
		public string PROJECTTYPE{ get; set; }
		public string SUBCONTCURRENCY{ get; set; }
		public decimal? SUBCONTCURRENCYRATE{ get; set; }
		public decimal? SUBCONTFUNCTIONALVALUE{ get; set; }
		public DateTime? APD_SCHSTARTDATE{ get; set; }
		public DateTime? APD_ACTRELDATE{ get; set; }
		public int? APPROVALENGGROUPID { get; set; }
		public DateTime? ERD_SCHSTARTDATE{ get; set; }
		public DateTime? ERD_ACTRELDATE{ get; set; }
		public int? DETAILINGENGGROUPID { get; set; }
		public string JOBFINNOTES{ get; set; }
		public string JOBPPDNOTES{ get; set; }
		public string JOBSHPNOTES{ get; set; }
		public string FREIGHTMODE{ get; set; }
		public DateTime? SPD_SCHSTARTDATE{ get; set; }
		public DateTime? SPD_ACTRELDATE{ get; set; }
		public DateTime? FAB_SCHSTARTDATE{ get; set; }
		public DateTime? FAB_ACTRELDATE{ get; set; }
		public DateTime? FAB_COMPSCHDATE{ get; set; }
		public DateTime? FAB_COMPACTDATE{ get; set; }
		public DateTime? SHP_SCHSTARTDATE{ get; set; }
		public DateTime? SHP_ACTUALSTARTDATE{ get; set; }
		public DateTime? SHP_SCHCOMPDATE{ get; set; }
		public DateTime? SHP_ACTUALCOMPDATE{ get; set; }
	}
}

