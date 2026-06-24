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
    public partial class REQUESTDETAIL : BASEENTITY
    {       
		private int? _Id;
		private string _TargetPhaseCode;
		private int? _TargetPhaseRev;
		private int? _RequestId;
		private REQUEST _embededRequest;

        public REQUESTDETAIL()
        {
		 _Id = null;
		 _TargetPhaseCode = null;
		 _TargetPhaseRev = null;
		 _RequestId = null;
		 _embededRequest = new REQUEST(); 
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

        public string  TARGETPHASECODE
        {
            get
            {
                return _TargetPhaseCode;
            }
            set
            {
                
                if ( value != _TargetPhaseCode)
                {
                    _TargetPhaseCode = value;
                    NotifyPropertyChanged("TARGETPHASECODE");

                }
            }
        }        

        public int?  TARGETPHASEREV
        {
            get
            {
                return _TargetPhaseRev;
            }
            set
            {
                
                if ( value != _TargetPhaseRev)
                {
                    _TargetPhaseRev = value;
                    NotifyPropertyChanged("TARGETPHASEREV");

                }
            }
        }        

        public int?  REQUESTID
        {
            get
            {
                return _RequestId;
            }
            set
            {
                
                if ( value != _RequestId)
                {
                    _RequestId = value;
                    NotifyPropertyChanged("REQUESTID");

                }
            }
        }        

		public REQUEST INNER_REQUEST
		{
			get
			{
				if(REQUESTID != null )
					  _embededRequest=REQUEST_DAL.Singleton_Instance.SelectBy_PK(REQUESTID);
				return  _embededRequest;
			}
			set
			{
				if (!value.Equals( _embededRequest))
				{
					 _embededRequest = value;
				}
			}
		}
    }
}




