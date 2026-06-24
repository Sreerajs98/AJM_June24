using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ADDRESS_BLL 
    {     
        private readonly static ADDRESS_BLL _sngltnBLL = new ADDRESS_BLL();
        
        private ADDRESS_BLL()        
        {
        } 

        public static ADDRESS_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ADDRESS_DAL DAL
        {
            get
            {
                return  ADDRESS_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ADDRESS rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ADDRESS rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}