using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class JOBPMDINFO_BLL 
    {     
        private readonly static JOBPMDINFO_BLL _sngltnBLL = new JOBPMDINFO_BLL();
        
        private JOBPMDINFO_BLL()        
        {
        } 

        public static JOBPMDINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public JOBPMDINFO_DAL DAL
        {
            get
            {
                return  JOBPMDINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(JOBPMDINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(JOBPMDINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}