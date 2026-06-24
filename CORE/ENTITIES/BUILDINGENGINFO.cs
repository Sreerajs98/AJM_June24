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
    public partial class BUILDINGENGINFO : BASEENTITY
    {       
		private int? _Id;
		private string _BuildingEngNotes;
		private string _BuildingCode;
		private int? _BuildingEngRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public BUILDINGENGINFO()
        {
		 _Id = null;
		 _BuildingEngNotes = null;
		 _BuildingCode = null;
		 _BuildingEngRev = null;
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

        public string  BUILDINGENGNOTES
        {
            get
            {
                return _BuildingEngNotes;
            }
            set
            {
                
                if ( value != _BuildingEngNotes)
                {
                    _BuildingEngNotes = value;
                    NotifyPropertyChanged("BUILDINGENGNOTES");

                }
            }
        }        

        public string  BUILDINGCODE
        {
            get
            {
                return _BuildingCode;
            }
            set
            {
                
                if ( value != _BuildingCode)
                {
                    _BuildingCode = value;
                    NotifyPropertyChanged("BUILDINGCODE");

                }
            }
        }        

        public int?  BUILDINGENGREV
        {
            get
            {
                return _BuildingEngRev;
            }
            set
            {
                
                if ( value != _BuildingEngRev)
                {
                    _BuildingEngRev = value;
                    NotifyPropertyChanged("BUILDINGENGREV");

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




