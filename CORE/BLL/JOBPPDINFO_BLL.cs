using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class JOBPPDINFO_BLL 
    {     
        private readonly static JOBPPDINFO_BLL _sngltnBLL = new JOBPPDINFO_BLL();
        
        private JOBPPDINFO_BLL()        
        {
        } 

        public static JOBPPDINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public JOBPPDINFO_DAL DAL
        {
            get
            {
                return  JOBPPDINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(JOBPPDINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(JOBPPDINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}