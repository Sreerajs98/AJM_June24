/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class APPLICATIONINFO_BLL 
    {     
        private readonly static APPLICATIONINFO_BLL _sngltnBLL = new APPLICATIONINFO_BLL();
        
        private APPLICATIONINFO_BLL()        
        {
        } 

        public static APPLICATIONINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public APPLICATIONINFO_DAL DAL
        {
            get
            {
                return  APPLICATIONINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(APPLICATIONINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(APPLICATIONINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}