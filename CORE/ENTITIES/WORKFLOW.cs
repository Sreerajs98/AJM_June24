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
    public partial class WORKFLOW : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _Remarks;
		private int? _EmailGroupId;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private List<REQUEST>  _embededRequestWorkflow;
		private List<STATUSCONFIG>  _embededStatusConfigWorkflow;
		private List<WORKFLOWDETAIL>  _embededWorkflowDetailWorkflow;

        public WORKFLOW()
        {
		 _Id = null;
		 _Name = null;
		 _Remarks = null;
		 _EmailGroupId = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _embededRequestWorkflow = new List<REQUEST>(); 
		 _embededStatusConfigWorkflow = new List<STATUSCONFIG>(); 
		 _embededWorkflowDetailWorkflow = new List<WORKFLOWDETAIL>(); 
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

        public string  NAME
        {
            get
            {
                return _Name;
            }
            set
            {
                
                if ( value != _Name)
                {
                    _Name = value;
                    NotifyPropertyChanged("NAME");

                }
            }
        }        

        public string  REMARKS
        {
            get
            {
                return _Remarks;
            }
            set
            {
                
                if ( value != _Remarks)
                {
                    _Remarks = value;
                    NotifyPropertyChanged("REMARKS");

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

		public List<REQUEST>  INNER_REQUESTWORKFLOW
		{
			get
			{
				 _embededRequestWorkflow.Clear();
				 _embededRequestWorkflow.AddRange(REQUEST_DAL.Singleton_Instance.SelectByFK_WorkflowId(ID));
				 return _embededRequestWorkflow;
			}
			set
			{
				if (!value.Equals( _embededRequestWorkflow))
				{
					 _embededRequestWorkflow = value;
				}
			}
		}
		public List<STATUSCONFIG>  INNER_STATUSCONFIGWORKFLOW
		{
			get
			{
				 _embededStatusConfigWorkflow.Clear();
				 _embededStatusConfigWorkflow.AddRange(STATUSCONFIG_DAL.Singleton_Instance.SelectByFK_WorkflowId(ID));
				 return _embededStatusConfigWorkflow;
			}
			set
			{
				if (!value.Equals( _embededStatusConfigWorkflow))
				{
					 _embededStatusConfigWorkflow = value;
				}
			}
		}
		public List<WORKFLOWDETAIL>  INNER_WORKFLOWDETAILWORKFLOW
		{
			get
			{
				 _embededWorkflowDetailWorkflow.Clear();
				 _embededWorkflowDetailWorkflow.AddRange(WORKFLOWDETAIL_DAL.Singleton_Instance.SelectByFK_WorkflowId(ID));
				 return _embededWorkflowDetailWorkflow;
			}
			set
			{
				if (!value.Equals( _embededWorkflowDetailWorkflow))
				{
					 _embededWorkflowDetailWorkflow = value;
				}
			}
		}
    }
}




