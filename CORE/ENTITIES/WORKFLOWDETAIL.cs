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
    public partial class WORKFLOWDETAIL : BASEENTITY
    {       
		private int? _Id;
		private int? _ApprovalOrder;
		private string _WorkflowDesc;
		private decimal? _ExpectedTAT;
		private int? _EscallationLevel;
		private int? _NextLevEscWfDtlId;
		private int? _EmailGroupId;
		private int? _WorkflowId;
		private int? _ApproverWFRoleId;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private WORKFLOWROLE _embededApproverWFRole;
		private WORKFLOW _embededWorkflow;

        public WORKFLOWDETAIL()
        {
		 _Id = null;
		 _ApprovalOrder = null;
		 _WorkflowDesc = null;
		 _ExpectedTAT = null;
		 _EscallationLevel = null;
		 _NextLevEscWfDtlId = null;
		 _EmailGroupId = null;
		 _WorkflowId = null;
		 _ApproverWFRoleId = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _embededApproverWFRole = new WORKFLOWROLE(); 
		 _embededWorkflow = new WORKFLOW(); 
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

        public string  WORKFLOWDESC
        {
            get
            {
                return _WorkflowDesc;
            }
            set
            {
                
                if ( value != _WorkflowDesc)
                {
                    _WorkflowDesc = value;
                    NotifyPropertyChanged("WORKFLOWDESC");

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

        public string  CREATEDBY
        {
            get
            {
                return _CreatedBy;
            }
            set
            {
                
                if ( value != _CreatedBy)
                {
                    _CreatedBy = value;
                    NotifyPropertyChanged("CREATEDBY");

                }
            }
        }        

        public string  UPDATEDBY
        {
            get
            {
                return _UpdatedBy;
            }
            set
            {
                
                if ( value != _UpdatedBy)
                {
                    _UpdatedBy = value;
                    NotifyPropertyChanged("UPDATEDBY");

                }
            }
        }        

        public DateTime?  CREATEDDATE
        {
            get
            {
                return _CreatedDate;
            }
            set
            {
                
                if ( value != _CreatedDate)
                {
                    _CreatedDate = value;
                    NotifyPropertyChanged("CREATEDDATE");

                }
            }
        }        

        public DateTime?  UPDATEDDATE
        {
            get
            {
                return _UpdatedDate;
            }
            set
            {
                
                if ( value != _UpdatedDate)
                {
                    _UpdatedDate = value;
                    NotifyPropertyChanged("UPDATEDDATE");

                }
            }
        }        

        public bool?  ISACTIVE
        {
            get
            {
                return _IsActive;
            }
            set
            {
                
                if ( value != _IsActive)
                {
                    _IsActive = value;
                    NotifyPropertyChanged("ISACTIVE");

                }
            }
        }        

		public WORKFLOWROLE INNER_APPROVERWFROLE
		{
			get
			{
				if(APPROVERWFROLEID != null )
					  _embededApproverWFRole=WORKFLOWROLE_DAL.Singleton_Instance.SelectBy_PK(APPROVERWFROLEID);
				return  _embededApproverWFRole;
			}
			set
			{
				if (!value.Equals( _embededApproverWFRole))
				{
					 _embededApproverWFRole = value;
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
    }
}




