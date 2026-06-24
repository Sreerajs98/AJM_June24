/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class USERINFO_BLL 
    {     
        private readonly static USERINFO_BLL _sngltnBLL = new USERINFO_BLL();
        
        private USERINFO_BLL()        
        {
        } 

        public static USERINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public USERINFO_DAL DAL
        {
            get
            {
                return  USERINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(USERINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(USERINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}