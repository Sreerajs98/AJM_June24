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
    public partial class USERROLE : BASEENTITY
    {       
		private int? _Id;
		private int? _Userid;
		private int? _Roleid;
		private DateTime? _Assigneddate;
		private bool  _Isactive;
		private string _Remarks;
		private ROLE _embededRole;
		private USER _embededUser;

        public USERROLE()
        {
		 _Id = null;
		 _Userid = null;
		 _Roleid = null;
		 _Assigneddate = null;
		 _Isactive = false;
		 _Remarks = null;
		 _embededRole = new ROLE();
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

		public ROLE INNER_ROLE
		{
			get
			{
				if(ROLEID != null )
				_embededRole=ROLE_DAL.Singleton_Instance.SelectBy_PK(ROLEID);
				return _embededRole;
			}
			set
			{
				if (!value.Equals(_embededRole))
				{
				_embededRole = value;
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




