using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PARTY_BLL 
    {     
        private readonly static PARTY_BLL _sngltnBLL = new PARTY_BLL();
        
        private PARTY_BLL()        
        {
        } 

        public static PARTY_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PARTY_DAL DAL
        {
            get
            {
                return  PARTY_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PARTY rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PARTY rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}