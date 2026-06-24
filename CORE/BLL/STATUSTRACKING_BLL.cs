using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class STATUSTRACKING_BLL 
    {     
        private readonly static STATUSTRACKING_BLL _sngltnBLL = new STATUSTRACKING_BLL();
        
        private STATUSTRACKING_BLL()        
        {
        } 

        public static STATUSTRACKING_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public STATUSTRACKING_DAL DAL
        {
            get
            {
                return  STATUSTRACKING_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(STATUSTRACKING rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(STATUSTRACKING rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}