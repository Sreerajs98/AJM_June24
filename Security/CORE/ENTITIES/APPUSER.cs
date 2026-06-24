/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/

using System;
using System.Text;
using System.Collections.Generic;
using Securities.DataAccessLogic;
using Securities.UtilityClasses;

namespace  Securities.Entities
{
    public partial class APPUSER : BASEENTITY
    {       
		private int? _Id;
		private int? _Appid;
		private int? _Userid;
		private DateTime? _Assigneddate;
		private string _Remarks;
		private bool  _Isactive;
		private USER _embededUser;

        public APPUSER()
        {
		 _Id = null;
		 _Appid = null;
		 _Userid = null;
		 _Assigneddate = null;
		 _Remarks = null;
		 _Isactive = false;
		 _embededUser = new USER();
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

        public int?  APPID
        {
            get
            {
                return _Appid;
            }
            set
            {
                
                if ( value != _Appid)
                {
                    _Appid = value;
                    NotifyPropertyChanged("APPID");

                }
            }
        }        

        public int?  USERID
        {
            get
            {
                return _Userid;
            }
            set
            {
                
                if ( value != _Userid)
                {
                    _Userid = value;
                    NotifyPropertyChanged("USERID");

                }
            }
        }        

        public DateTime?  ASSIGNEDDATE
        {
            get
            {
                return _Assigneddate;
            }
            set
            {
                
                if ( value != _Assigneddate)
                {
                    _Assigneddate = value;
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

        public bool  ISACTIVE
        {
            get
            {
                return _Isactive;
            }
            set
            {
                
                if ( value != _Isactive)
                {
                    _Isactive = value;
                    NotifyPropertyChanged("ISACTIVE");

                }
            }
        }        

		public USER INNER_USER
		{
			get
			{
				if(USERID != null )
				_embededUser=USER_DAL.Singleton_Instance.SelectBy_PK(USERID);
				return _embededUser;
			}
			set
			{
				if (!value.Equals(_embededUser))
				{
				_embededUser = value;
				}
			}
		}
    }
}




