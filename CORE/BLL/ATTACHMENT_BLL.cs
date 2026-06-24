using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ATTACHMENT_BLL 
    {     
        private readonly static ATTACHMENT_BLL _sngltnBLL = new ATTACHMENT_BLL();
        
        private ATTACHMENT_BLL()        
        {
        } 

        public static ATTACHMENT_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ATTACHMENT_DAL DAL
        {
            get
            {
                return  ATTACHMENT_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ATTACHMENT rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ATTACHMENT rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}