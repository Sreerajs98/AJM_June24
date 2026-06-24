/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class ROLESINFO_BLL 
    {     
        private readonly static ROLESINFO_BLL _sngltnBLL = new ROLESINFO_BLL();
        
        private ROLESINFO_BLL()        
        {
        } 

        public static ROLESINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ROLESINFO_DAL DAL
        {
            get
            {
                return  ROLESINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ROLESINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ROLESINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}