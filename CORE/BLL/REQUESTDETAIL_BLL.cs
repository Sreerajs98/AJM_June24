using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class REQUESTDETAIL_BLL 
    {     
        private readonly static REQUESTDETAIL_BLL _sngltnBLL = new REQUESTDETAIL_BLL();
        
        private REQUESTDETAIL_BLL()        
        {
        } 

        public static REQUESTDETAIL_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public REQUESTDETAIL_DAL DAL
        {
            get
            {
                return  REQUESTDETAIL_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(REQUESTDETAIL rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(REQUESTDETAIL rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}