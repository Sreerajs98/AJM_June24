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
    public partial class WORKFLOWUSER : BASEENTITY
    {       
		private int? _Id;
		private int? _WorkflowRoleId;
		private int? _WorkflowUserId;
		private DateTime? _AssignedDate;
		private string _Remarks;
		private bool?  _IsActive;

        public WORKFLOWUSER()
        {
		 _Id = null;
		 _WorkflowRoleId = null;
		 _WorkflowUserId = null;
		 _AssignedDate = null;
		 _Remarks = null;
		 _IsActive = false;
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

        public int?  WORKFLOWROLEID
        {
            get
            {
                return _WorkflowRoleId;
            }
            set
            {
                
                if ( value != _WorkflowRoleId)
                {
                    _WorkflowRoleId = value;
                    NotifyPropertyChanged("WORKFLOWROLEID");

                }
            }
        }        

        public int?  WORKFLOWUSERID
        {
            get
            {
                return _WorkflowUserId;
            }
            set
            {
                
                if ( value != _WorkflowUserId)
                {
                    _WorkflowUserId = value;
                    NotifyPropertyChanged("WORKFLOWUSERID");

                }
            }
        }        

        public DateTime?  ASSIGNEDDATE
        {
            get
            {
                return _AssignedDate;
            }
            set
            {
                
                if ( value != _AssignedDate)
                {
                    _AssignedDate = value;
                    NotifyPropertyChanged("ASSIGNEDDATE");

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

    }
}




