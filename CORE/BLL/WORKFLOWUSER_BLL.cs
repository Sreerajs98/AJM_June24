using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class WORKFLOWUSER_BLL 
    {     
        private readonly static WORKFLOWUSER_BLL _sngltnBLL = new WORKFLOWUSER_BLL();
        
        private WORKFLOWUSER_BLL()        
        {
        } 

        public static WORKFLOWUSER_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public WORKFLOWUSER_DAL DAL
        {
            get
            {
                return  WORKFLOWUSER_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(WORKFLOWUSER rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(WORKFLOWUSER rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}