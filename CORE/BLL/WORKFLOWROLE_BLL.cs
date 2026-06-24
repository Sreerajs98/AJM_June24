using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class WORKFLOWROLE_BLL 
    {     
        private readonly static WORKFLOWROLE_BLL _sngltnBLL = new WORKFLOWROLE_BLL();
        
        private WORKFLOWROLE_BLL()        
        {
        } 

        public static WORKFLOWROLE_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public WORKFLOWROLE_DAL DAL
        {
            get
            {
                return  WORKFLOWROLE_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(WORKFLOWROLE rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(WORKFLOWROLE rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}