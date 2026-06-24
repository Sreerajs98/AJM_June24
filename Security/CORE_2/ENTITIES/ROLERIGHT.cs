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
    public partial class ROLERIGHT : BASEENTITY
    {       
		private int? _Id;
		private int? _Roleid;
		private int? _Rightid;
		private DateTime? _Assigneddate;
		private bool  _Isactive;
		private string _Remarks;
		private RIGHTSINFO _embededRightsinfo;
		private ROLESINFO _embededRolesinfo;

        public ROLERIGHT()
        {
		 _Id = null;
		 _Roleid = null;
		 _Rightid = null;
		 _Assigneddate = null;
		 _Isactive = false;
		 _Remarks = null;
		 _embededRightsinfo = new RIGHTSINFO();
		 _embededRolesinfo = new ROLESINFO();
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

        public int?  RIGHTID
        {
            get
            {
                return _Rightid;
            }
            set
            {
                
                if ( value != _Rightid)
                {
                    _Rightid = value;
                    NotifyPropertyChanged("RIGHTID");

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

		public RIGHTSINFO INNER_RIGHTSINFO
		{
			get
			{
				if(RIGHTID != null )
				_embededRightsinfo=RIGHTSINFO_DAL.Singleton_Instance.SelectBy_PK(RIGHTID);
				return _embededRightsinfo;
			}
			set
			{
				if (!value.Equals(_embededRightsinfo))
				{
				_embededRightsinfo = value;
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
    }
}




