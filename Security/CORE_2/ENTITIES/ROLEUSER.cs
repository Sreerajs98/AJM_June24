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
    public partial class ROLEUSER : BASEENTITY
    {       
		private int? _Id;
		private int? _Userid;
		private int? _Roleid;
		private DateTime? _Assigneddate;
		private bool  _Isactive;
		private string _Remarks;
		private ROLESINFO _embededRolesinfo;
		private USERINFO _embededUserinfo;

        public ROLEUSER()
        {
		 _Id = null;
		 _Userid = null;
		 _Roleid = null;
		 _Assigneddate = null;
		 _Isactive = false;
		 _Remarks = null;
		 _embededRolesinfo = new ROLESINFO();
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

        public int?  ROLEID
        {
            get
            {
                return _Roleid;
            }
            set
            {
                
                if ( value != _Roleid)
                {
                    _Roleid = value;
                    NotifyPropertyChanged("ROLEID");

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

		public ROLESINFO INNER_ROLESINFO
		{
			get
			{
				if(ROLEID != null )
				_embededRolesinfo=ROLESINFO_DAL.Singleton_Instance.SelectBy_PK(ROLEID);
				return _embededRolesinfo;
			}
			set
			{
				if (!value.Equals(_embededRolesinfo))
				{
				_embededRolesinfo = value;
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




