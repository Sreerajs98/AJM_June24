using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class OFFICELOOKUP_BLL 
    {     
        private readonly static OFFICELOOKUP_BLL _sngltnBLL = new OFFICELOOKUP_BLL();
        
        private OFFICELOOKUP_BLL()        
        {
        } 

        public static OFFICELOOKUP_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public OFFICELOOKUP_DAL DAL
        {
            get
            {
                return  OFFICELOOKUP_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(OFFICELOOKUP rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(OFFICELOOKUP rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}