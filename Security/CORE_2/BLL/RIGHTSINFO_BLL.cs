/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class RIGHTSINFO_BLL 
    {     
        private readonly static RIGHTSINFO_BLL _sngltnBLL = new RIGHTSINFO_BLL();
        
        private RIGHTSINFO_BLL()        
        {
        } 

        public static RIGHTSINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public RIGHTSINFO_DAL DAL
        {
            get
            {
                return  RIGHTSINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(RIGHTSINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(RIGHTSINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}