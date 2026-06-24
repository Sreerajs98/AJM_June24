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
    public partial class ROLESINFO : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _Description;
		private bool  _Isactive;
		private int? _Appid;
		private List<ROLERIGHT> _embededRolerights;
		private List<ROLEUSER> _embededRoleusers;

        public ROLESINFO()
        {
		 _Id = null;
		 _Name = null;
		 _Description = null;
		 _Isactive = false;
		 _Appid = null;
		 _embededRolerights = new List<ROLERIGHT>();
		 _embededRoleusers = new List<ROLEUSER>();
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

        public string  NAME
        {
            get
            {
                return _Name;
            }
            set
            {
                
                if ( value != _Name)
                {
                    _Name = value;
                    NotifyPropertyChanged("NAME");

                }
            }
        }        

        public string  DESCRIPTION
        {
            get
            {
                return _Description;
            }
            set
            {
                
                if ( value != _Description)
                {
                    _Description = value;
                    NotifyPropertyChanged("DESCRIPTION");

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

		public List<ROLERIGHT> INNER_ROLERIGHTS
		{
			get
			{
				_embededRolerights.Clear();
				_embededRolerights.AddRange(ROLERIGHT_DAL.Singleton_Instance.SelectByFK_Roleid(ID));
				return _embededRolerights;
			}
			set
			{
				if (!value.Equals(_embededRolerights))
				{
				_embededRolerights = value;
				}
			}
		}
		public List<ROLEUSER> INNER_ROLEUSERS
		{
			get
			{
				_embededRoleusers.Clear();
				_embededRoleusers.AddRange(ROLEUSER_DAL.Singleton_Instance.SelectByFK_Roleid(ID));
				return _embededRoleusers;
			}
			set
			{
				if (!value.Equals(_embededRoleusers))
				{
				_embededRoleusers = value;
				}
			}
		}
    }
}




