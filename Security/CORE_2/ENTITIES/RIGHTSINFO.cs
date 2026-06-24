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
    public partial class RIGHTSINFO : BASEENTITY
    {       
		private int? _Id;
		private string _Formname;
		private string _Controlname;
		private string _Controltype;
		private int? _Appid;
		private string _Remarks;
		private APPLICATIONINFO _embededApplicationinfo;
		private List<ROLERIGHT> _embededRolerights;

        public RIGHTSINFO()
        {
		 _Id = null;
		 _Formname = null;
		 _Controlname = null;
		 _Controltype = null;
		 _Appid = null;
		 _Remarks = null;
		 _embededApplicationinfo = new APPLICATIONINFO();
		 _embededRolerights = new List<ROLERIGHT>();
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

        public string  FORMNAME
        {
            get
            {
                return _Formname;
            }
            set
            {
                
                if ( value != _Formname)
                {
                    _Formname = value;
                    NotifyPropertyChanged("FORMNAME");

                }
            }
        }        

        public string  CONTROLNAME
        {
            get
            {
                return _Controlname;
            }
            set
            {
                
                if ( value != _Controlname)
                {
                    _Controlname = value;
                    NotifyPropertyChanged("CONTROLNAME");

                }
            }
        }        

        public string  CONTROLTYPE
        {
            get
            {
                return _Controltype;
            }
            set
            {
                
                if ( value != _Controltype)
                {
                    _Controltype = value;
                    NotifyPropertyChanged("CONTROLTYPE");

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

		public APPLICATIONINFO INNER_APPLICATIONINFO
		{
			get
			{
				if(APPID != null )
				_embededApplicationinfo=APPLICATIONINFO_DAL.Singleton_Instance.SelectBy_PK(APPID);
				return _embededApplicationinfo;
			}
			set
			{
				if (!value.Equals(_embededApplicationinfo))
				{
				_embededApplicationinfo = value;
				}
			}
		}
		public List<ROLERIGHT> INNER_ROLERIGHTS
		{
			get
			{
				_embededRolerights.Clear();
				_embededRolerights.AddRange(ROLERIGHT_DAL.Singleton_Instance.SelectByFK_Rightid(ID));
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
    }
}




