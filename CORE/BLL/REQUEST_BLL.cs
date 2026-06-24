using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class REQUEST_BLL 
    {     
        private readonly static REQUEST_BLL _sngltnBLL = new REQUEST_BLL();
        
        private REQUEST_BLL()        
        {
        } 

        public static REQUEST_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public REQUEST_DAL DAL
        {
            get
            {
                return  REQUEST_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(REQUEST rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(REQUEST rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}