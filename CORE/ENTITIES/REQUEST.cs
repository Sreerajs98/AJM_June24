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
    public partial class REQUEST : BASEENTITY
    {       
		private int? _Id;
		private string _ApprovalStatus;
		private DateTime? _RequestDate;
		private int? _RequestedPhaseStatus;
		private string _RequestDesc;
		private int? _RequestorId;
		private int? _EmailGroupId;
		private int? _WorkflowId;
		private WORKFLOW _embededWorkflow;
		private List<REQUESTDETAIL>  _embededRequestDetailRequest;

        public REQUEST()
        {
		 _Id = null;
		 _ApprovalStatus = null;
		 _RequestDate = null;
		 _RequestedPhaseStatus = null;
		 _RequestDesc = null;
		 _RequestorId = null;
		 _EmailGroupId = null;
		 _WorkflowId = null;
		 _embededWorkflow = new WORKFLOW(); 
		 _embededRequestDetailRequest = new List<REQUESTDETAIL>(); 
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

        public string  REQUESTDESC
        {
            get
            {
                return _RequestDesc;
            }
            set
            {
                
                if ( value != _RequestDesc)
                {
                    _RequestDesc = value;
                    NotifyPropertyChanged("REQUESTDESC");

                }
            }
        }        

        public int?  REQUESTORID
        {
            get
            {
                return _RequestorId;
            }
            set
            {
                
                if ( value != _RequestorId)
                {
                    _RequestorId = value;
                    NotifyPropertyChanged("REQUESTORID");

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

        public int?  WORKFLOWID
        {
            get
            {
                return _WorkflowId;
            }
            set
            {
                
                if ( value != _WorkflowId)
                {
                    _WorkflowId = value;
                    NotifyPropertyChanged("WORKFLOWID");

                }
            }
        }        

		public WORKFLOW INNER_WORKFLOW
		{
			get
			{
				if(WORKFLOWID != null )
					  _embededWorkflow=WORKFLOW_DAL.Singleton_Instance.SelectBy_PK(WORKFLOWID);
				return  _embededWorkflow;
			}
			set
			{
				if (!value.Equals( _embededWorkflow))
				{
					 _embededWorkflow = value;
				}
			}
		}
		public List<REQUESTDETAIL>  INNER_REQUESTDETAILREQUEST
		{
			get
			{
				 _embededRequestDetailRequest.Clear();
				 _embededRequestDetailRequest.AddRange(REQUESTDETAIL_DAL.Singleton_Instance.SelectByFK_RequestId(ID));
				 return _embededRequestDetailRequest;
			}
			set
			{
				if (!value.Equals( _embededRequestDetailRequest))
				{
					 _embededRequestDetailRequest = value;
				}
			}
		}
    }
}




