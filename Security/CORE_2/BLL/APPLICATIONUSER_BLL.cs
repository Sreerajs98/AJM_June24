/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class APPLICATIONUSER_BLL 
    {     
        private readonly static APPLICATIONUSER_BLL _sngltnBLL = new APPLICATIONUSER_BLL();
        
        private APPLICATIONUSER_BLL()        
        {
        } 

        public static APPLICATIONUSER_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public APPLICATIONUSER_DAL DAL
        {
            get
            {
                return  APPLICATIONUSER_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(APPLICATIONUSER rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(APPLICATIONUSER rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}