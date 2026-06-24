using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class STATUSCONFIG_BLL 
    {     
        private readonly static STATUSCONFIG_BLL _sngltnBLL = new STATUSCONFIG_BLL();
        
        private STATUSCONFIG_BLL()        
        {
        } 

        public static STATUSCONFIG_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public STATUSCONFIG_DAL DAL
        {
            get
            {
                return  STATUSCONFIG_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(STATUSCONFIG rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(STATUSCONFIG rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}