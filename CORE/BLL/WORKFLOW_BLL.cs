using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class WORKFLOW_BLL 
    {     
        private readonly static WORKFLOW_BLL _sngltnBLL = new WORKFLOW_BLL();
        
        private WORKFLOW_BLL()        
        {
        } 

        public static WORKFLOW_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public WORKFLOW_DAL DAL
        {
            get
            {
                return  WORKFLOW_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(WORKFLOW rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(WORKFLOW rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}