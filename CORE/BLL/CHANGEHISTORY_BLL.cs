using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class CHANGEHISTORY_BLL 
    {     
        private readonly static CHANGEHISTORY_BLL _sngltnBLL = new CHANGEHISTORY_BLL();
        
        private CHANGEHISTORY_BLL()        
        {
        } 

        public static CHANGEHISTORY_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public CHANGEHISTORY_DAL DAL
        {
            get
            {
                return  CHANGEHISTORY_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(CHANGEHISTORY rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(CHANGEHISTORY rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}