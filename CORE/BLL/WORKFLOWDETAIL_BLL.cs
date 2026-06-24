using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class WORKFLOWDETAIL_BLL 
    {     
        private readonly static WORKFLOWDETAIL_BLL _sngltnBLL = new WORKFLOWDETAIL_BLL();
        
        private WORKFLOWDETAIL_BLL()        
        {
        } 

        public static WORKFLOWDETAIL_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public WORKFLOWDETAIL_DAL DAL
        {
            get
            {
                return  WORKFLOWDETAIL_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(WORKFLOWDETAIL rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(WORKFLOWDETAIL rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}