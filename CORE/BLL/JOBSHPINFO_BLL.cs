using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class JOBSHPINFO_BLL 
    {     
        private readonly static JOBSHPINFO_BLL _sngltnBLL = new JOBSHPINFO_BLL();
        
        private JOBSHPINFO_BLL()        
        {
        } 

        public static JOBSHPINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public JOBSHPINFO_DAL DAL
        {
            get
            {
                return  JOBSHPINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(JOBSHPINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(JOBSHPINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}