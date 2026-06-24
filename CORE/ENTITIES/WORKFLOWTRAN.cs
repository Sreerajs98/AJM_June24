/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:32 AM
--------------------------------------------------*/
using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class WORKFLOWTRAN : BASEENTITY
    {       
		private int? _Id;
		private int? _ReqId;
		private int? _WfDetailId;
		private string _ApproverId;
		private int? _ApproverWFRoleId;
		private int? _ApprovalOrder;
		private DateTime? _RequestDate;
		private DateTime? _ApprovedDate;
		private decimal? _ExpectedTAT;
		private decimal? _ActualTAT;
		private string _RequestingStatus;
		private string _ApprovalStatus;
		private int? _EscallationLevel;
		private int? _NextLevEscWfDtlId;
		private int? _EmailGroupId;
		private string _ApproverRemarks;
		private int? _RequestedPhaseStatus;

        public WORKFLOWTRAN()
        {
		 _Id = null;
		 _ReqId = null;
		 _WfDetailId = null;
		 _ApproverId = null;
		 _ApproverWFRoleId = null;
		 _ApprovalOrder = null;
		 _RequestDate = null;
		 _ApprovedDate = null;
		 _ExpectedTAT = null;
		 _ActualTAT = null;
		 _RequestingStatus = null;
		 _ApprovalStatus = null;
		 _EscallationLevel = null;
		 _NextLevEscWfDtlId = null;
		 _EmailGroupId = null;
		 _ApproverRemarks = null;
		 _RequestedPhaseStatus = null;
        }        

        public int?  ID
        {
            get
            {
                return _Id;
            }
            set
            {
                
                if ( value != _Id)
                {
                    _Id = value;
                    NotifyPropertyChanged("ID");

                }
            }
        }        

        public int?  REQID
        {
            get
            {
                return _ReqId;
            }
            set
            {
                
                if ( value != _ReqId)
                {
                    _ReqId = value;
                    NotifyPropertyChanged("REQID");

                }
            }
        }        

        public int?  WFDETAILID
        {
            get
            {
                return _WfDetailId;
            }
            set
            {
                
                if ( value != _WfDetailId)
                {
                    _WfDetailId = value;
                    NotifyPropertyChanged("WFDETAILID");

                }
            }
        }        

        public string  APPROVERID
        {
            get
            {
                return _ApproverId;
            }
            set
            {
                
                if ( value != _ApproverId)
                {
                    _ApproverId = value;
                    NotifyPropertyChanged("APPROVERID");

                }
            }
        }        

        public int?  APPROVERWFROLEID
        {
            get
            {
                return _ApproverWFRoleId;
            }
            set
            {
                
                if ( value != _ApproverWFRoleId)
                {
                    _ApproverWFRoleId = value;
                    NotifyPropertyChanged("APPROVERWFROLEID");

                }
            }
        }        

        public int?  APPROVALORDER
        {
            get
            {
                return _ApprovalOrder;
            }
            set
            {
                
                if ( value != _ApprovalOrder)
                {
                    _ApprovalOrder = value;
                    NotifyPropertyChanged("APPROVALORDER");

                }
            }
        }        

        public DateTime?  REQUESTDATE
        {
            get
            {
                return _RequestDate;
            }
            set
            {
                
                if ( value != _RequestDate)
                {
                    _RequestDate = value;
                    NotifyPropertyChanged("REQUESTDATE");

                }
            }
        }        

        public DateTime?  APPROVEDDATE
        {
            get
            {
                return _ApprovedDate;
            }
            set
            {
                
                if ( value != _ApprovedDate)
                {
                    _ApprovedDate = value;
                    NotifyPropertyChanged("APPROVEDDATE");

                }
            }
        }        

        public decimal?  EXPECTEDTAT
        {
            get
            {
                return _ExpectedTAT;
            }
            set
            {
                
                if ( value != _ExpectedTAT)
                {
                    _ExpectedTAT = value;
                    NotifyPropertyChanged("EXPECTEDTAT");

                }
            }
        }        

        public decimal?  ACTUALTAT
        {
            get
            {
                return _ActualTAT;
            }
            set
            {
                
                if ( value != _ActualTAT)
                {
                    _ActualTAT = value;
                    NotifyPropertyChanged("ACTUALTAT");

                }
            }
        }        

        public string  REQUESTINGSTATUS
        {
            get
            {
                return _RequestingStatus;
            }
            set
            {
                
                if ( value != _RequestingStatus)
                {
                    _RequestingStatus = value;
                    NotifyPropertyChanged("REQUESTINGSTATUS");

                }
            }
        }        

        public string  APPROVALSTATUS
        {
            get
            {
                return _ApprovalStatus;
            }
            set
            {
                
                if ( value != _ApprovalStatus)
                {
                    _ApprovalStatus = value;
                    NotifyPropertyChanged("APPROVALSTATUS");

                }
            }
        }        

        public int?  ESCALLATIONLEVEL
        {
            get
            {
                return _EscallationLevel;
            }
            set
            {
                
                if ( value != _EscallationLevel)
                {
                    _EscallationLevel = value;
                    NotifyPropertyChanged("ESCALLATIONLEVEL");

                }
            }
        }        

        public int?  NEXTLEVESCWFDTLID
        {
            get
            {
                return _NextLevEscWfDtlId;
            }
            set
            {
                
                if ( value != _NextLevEscWfDtlId)
                {
                    _NextLevEscWfDtlId = value;
                    NotifyPropertyChanged("NEXTLEVESCWFDTLID");

                }
            }
        }        

        public int?  EMAILGROUPID
        {
            get
            {
                return _EmailGroupId;
            }
            set
            {
                
                if ( value != _EmailGroupId)
                {
                    _EmailGroupId = value;
                    NotifyPropertyChanged("EMAILGROUPID");

                }
            }
        }        

        public string  APPROVERREMARKS
        {
            get
            {
                return _ApproverRemarks;
            }
            set
            {
                
                if ( value != _ApproverRemarks)
                {
                    _ApproverRemarks = value;
                    NotifyPropertyChanged("APPROVERREMARKS");

                }
            }
        }        

        public int?  REQUESTEDPHASESTATUS
        {
            get
            {
                return _RequestedPhaseStatus;
            }
            set
            {
                
                if ( value != _RequestedPhaseStatus)
                {
                    _RequestedPhaseStatus = value;
                    NotifyPropertyChanged("REQUESTEDPHASESTATUS");

                }
            }
        }        

    }
}




