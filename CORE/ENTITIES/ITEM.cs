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
    public partial class ITEM : BASEENTITY
    {       
		private int? _Id;
		private int? _ItemsCode;
		private string _ItemDesc;
		private int? _UOMId;
		private int? _CategoryId;
		private int? _PhaseId;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private PHASE _embededPhase;

        public ITEM()
        {
		 _Id = null;
		 _ItemsCode = null;
		 _ItemDesc = null;
		 _UOMId = null;
		 _CategoryId = null;
		 _PhaseId = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _embededPhase = new PHASE(); 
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

        public int?  ITEMSCODE
        {
            get
            {
                return _ItemsCode;
            }
            set
            {
                
                if ( value != _ItemsCode)
                {
                    _ItemsCode = value;
                    NotifyPropertyChanged("ITEMSCODE");

                }
            }
        }        

        public string  ITEMDESC
        {
            get
            {
                return _ItemDesc;
            }
            set
            {
                
                if ( value != _ItemDesc)
                {
                    _ItemDesc = value;
                    NotifyPropertyChanged("ITEMDESC");

                }
            }
        }        

        public int?  UOMID
        {
            get
            {
                return _UOMId;
            }
            set
            {
                
                if ( value != _UOMId)
                {
                    _UOMId = value;
                    NotifyPropertyChanged("UOMID");

                }
            }
        }        

        public int?  CATEGORYID
        {
            get
            {
                return _CategoryId;
            }
            set
            {
                
                if ( value != _CategoryId)
                {
                    _CategoryId = value;
                    NotifyPropertyChanged("CATEGORYID");

                }
            }
        }        

        public int?  PHASEID
        {
            get
            {
                return _PhaseId;
            }
            set
            {
                
                if ( value != _PhaseId)
                {
                    _PhaseId = value;
                    NotifyPropertyChanged("PHASEID");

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

		public PHASE INNER_PHASE
		{
			get
			{
				if(PHASEID != null )
					  _embededPhase=PHASE_DAL.Singleton_Instance.SelectBy_PK(PHASEID);
				return  _embededPhase;
			}
			set
			{
				if (!value.Equals( _embededPhase))
				{
					 _embededPhase = value;
				}
			}
		}
    }
}




