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
    public partial class PHASETYPE : BASEENTITY
    {       
		private int? _Id;
		private string _PhaseTypeCode;
		private string _PhaseDesc;
		private string _PhaseRange;
		private int? _RangeStart;
		private int? _RangeEnd;
		private bool?  _IsActive;
		private List<PHASE>  _embededPhasePhaseType;

        public PHASETYPE()
        {
		 _Id = null;
		 _PhaseTypeCode = null;
		 _PhaseDesc = null;
		 _PhaseRange = null;
		 _RangeStart = null;
		 _RangeEnd = null;
		 _IsActive = false;
		 _embededPhasePhaseType = new List<PHASE>(); 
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

        public string  PHASETYPECODE
        {
            get
            {
                return _PhaseTypeCode;
            }
            set
            {
                
                if ( value != _PhaseTypeCode)
                {
                    _PhaseTypeCode = value;
                    NotifyPropertyChanged("PHASETYPECODE");

                }
            }
        }        

        public string  PHASEDESC
        {
            get
            {
                return _PhaseDesc;
            }
            set
            {
                
                if ( value != _PhaseDesc)
                {
                    _PhaseDesc = value;
                    NotifyPropertyChanged("PHASEDESC");

                }
            }
        }        

        public string  PHASERANGE
        {
            get
            {
                return _PhaseRange;
            }
            set
            {
                
                if ( value != _PhaseRange)
                {
                    _PhaseRange = value;
                    NotifyPropertyChanged("PHASERANGE");

                }
            }
        }        

        public int?  RANGESTART
        {
            get
            {
                return _RangeStart;
            }
            set
            {
                
                if ( value != _RangeStart)
                {
                    _RangeStart = value;
                    NotifyPropertyChanged("RANGESTART");

                }
            }
        }        

        public int?  RANGEEND
        {
            get
            {
                return _RangeEnd;
            }
            set
            {
                
                if ( value != _RangeEnd)
                {
                    _RangeEnd = value;
                    NotifyPropertyChanged("RANGEEND");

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

		public List<PHASE>  INNER_PHASEPHASETYPE
		{
			get
			{
				 _embededPhasePhaseType.Clear();
				 _embededPhasePhaseType.AddRange(PHASE_DAL.Singleton_Instance.SelectByFK_PhaseTypeId(ID));
				 return _embededPhasePhaseType;
			}
			set
			{
				if (!value.Equals( _embededPhasePhaseType))
				{
					 _embededPhasePhaseType = value;
				}
			}
		}
    }
}




