using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class JOBENGINFO_BLL 
    {     
        private readonly static JOBENGINFO_BLL _sngltnBLL = new JOBENGINFO_BLL();
        
        private JOBENGINFO_BLL()        
        {
        } 

        public static JOBENGINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public JOBENGINFO_DAL DAL
        {
            get
            {
                return  JOBENGINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(JOBENGINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(JOBENGINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}