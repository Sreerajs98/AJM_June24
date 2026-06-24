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
    public partial class APPLICATIONUSER : BASEENTITY
    {       
		private int? _Id;
		private int? _Appid;
		private int? _Userid;
		private DateTime? _Assigneddate;
		private bool  _Isactive;
		private string _Remarks;
		private USERINFO _embededUserinfo;

        public APPLICATIONUSER()
        {
		 _Id = null;
		 _Appid = null;
		 _Userid = null;
		 _Assigneddate = null;
		 _Isactive = false;
		 _Remarks = null;
		 _embededUserinfo = new USERINFO();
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

		public USERINFO INNER_USERINFO
		{
			get
			{
				if(USERID != null )
				_embededUserinfo=USERINFO_DAL.Singleton_Instance.SelectBy_PK(USERID);
				return _embededUserinfo;
			}
			set
			{
				if (!value.Equals(_embededUserinfo))
				{
				_embededUserinfo = value;
				}
			}
		}
    }
}




