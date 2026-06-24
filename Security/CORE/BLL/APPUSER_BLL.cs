using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class APPUSER_BLL 
    {     
        private readonly static APPUSER_BLL _sngltnBLL = new APPUSER_BLL();
        
        private APPUSER_BLL()        
        {
        } 

        public static APPUSER_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public APPUSER_DAL DAL
        {
            get
            {
                return  APPUSER_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(APPUSER rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(APPUSER rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}