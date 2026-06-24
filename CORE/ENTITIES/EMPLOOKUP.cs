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
    public partial class EMPLOOKUP : BASEENTITY
    {       
		private int? _Id;
		private string _EmpName;
		private string _EmpDetails;
		private string _EmpType;
		private int? _UserId;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public EMPLOOKUP()
        {
		 _Id = null;
		 _EmpName = null;
		 _EmpDetails = null;
		 _EmpType = null;
		 _UserId = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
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

        public string  EMPNAME
        {
            get
            {
                return _EmpName;
            }
            set
            {
                
                if ( value != _EmpName)
                {
                    _EmpName = value;
                    NotifyPropertyChanged("EMPNAME");

                }
            }
        }        

        public string  EMPDETAILS
        {
            get
            {
                return _EmpDetails;
            }
            set
            {
                
                if ( value != _EmpDetails)
                {
                    _EmpDetails = value;
                    NotifyPropertyChanged("EMPDETAILS");

                }
            }
        }        

        public string  EMPTYPE
        {
            get
            {
                return _EmpType;
            }
            set
            {
                
                if ( value != _EmpType)
                {
                    _EmpType = value;
                    NotifyPropertyChanged("EMPTYPE");

                }
            }
        }        

        public int?  USERID
        {
            get
            {
                return _UserId;
            }
            set
            {
                
                if ( value != _UserId)
                {
                    _UserId = value;
                    NotifyPropertyChanged("USERID");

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

    }
}




