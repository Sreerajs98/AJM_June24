using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class DOCUMENTTYPE_BLL 
    {     
        private readonly static DOCUMENTTYPE_BLL _sngltnBLL = new DOCUMENTTYPE_BLL();
        
        private DOCUMENTTYPE_BLL()        
        {
        } 

        public static DOCUMENTTYPE_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public DOCUMENTTYPE_DAL DAL
        {
            get
            {
                return  DOCUMENTTYPE_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(DOCUMENTTYPE rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(DOCUMENTTYPE rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}