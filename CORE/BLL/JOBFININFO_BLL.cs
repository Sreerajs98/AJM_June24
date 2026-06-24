using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class JOBFININFO_BLL 
    {     
        private readonly static JOBFININFO_BLL _sngltnBLL = new JOBFININFO_BLL();
        
        private JOBFININFO_BLL()        
        {
        } 

        public static JOBFININFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public JOBFININFO_DAL DAL
        {
            get
            {
                return  JOBFININFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(JOBFININFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(JOBFININFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}