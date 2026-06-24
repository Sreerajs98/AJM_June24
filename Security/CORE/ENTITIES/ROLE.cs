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
    public partial class ROLE : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _Description;
		private int? _Appid;
		private bool  _Isactive;
		private List<USERROLE> _embededUserroles;

        public ROLE()
        {
		 _Id = null;
		 _Name = null;
		 _Description = null;
		 _Appid = null;
		 _Isactive = false;
		 _embededUserroles = new List<USERROLE>();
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

		public List<USERROLE> INNER_USERROLES
		{
			get
			{
				_embededUserroles.Clear();
				_embededUserroles.AddRange(USERROLE_DAL.Singleton_Instance.SelectByFK_Roleid(ID));
				return _embededUserroles;
			}
			set
			{
				if (!value.Equals(_embededUserroles))
				{
				_embededUserroles = value;
				}
			}
		}
    }
}




