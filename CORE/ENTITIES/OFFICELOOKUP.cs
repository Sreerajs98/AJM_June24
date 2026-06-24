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
    public partial class OFFICELOOKUP : BASEENTITY
    {       
		private int? _Id;
		private string _OfficeName;
		private string _OfficeDetails;
		private string _OfficeType;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public OFFICELOOKUP()
        {
		 _Id = null;
		 _OfficeName = null;
		 _OfficeDetails = null;
		 _OfficeType = null;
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

        public string  OFFICENAME
        {
            get
            {
                return _OfficeName;
            }
            set
            {
                
                if ( value != _OfficeName)
                {
                    _OfficeName = value;
                    NotifyPropertyChanged("OFFICENAME");

                }
            }
        }        

        public string  OFFICEDETAILS
        {
            get
            {
                return _OfficeDetails;
            }
            set
            {
                
                if ( value != _OfficeDetails)
                {
                    _OfficeDetails = value;
                    NotifyPropertyChanged("OFFICEDETAILS");

                }
            }
        }        

        public string  OFFICETYPE
        {
            get
            {
                return _OfficeType;
            }
            set
            {
                
                if ( value != _OfficeType)
                {
                    _OfficeType = value;
                    NotifyPropertyChanged("OFFICETYPE");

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




