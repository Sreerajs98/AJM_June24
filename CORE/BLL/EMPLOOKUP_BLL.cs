using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class EMPLOOKUP_BLL 
    {     
        private readonly static EMPLOOKUP_BLL _sngltnBLL = new EMPLOOKUP_BLL();
        
        private EMPLOOKUP_BLL()        
        {
        } 

        public static EMPLOOKUP_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public EMPLOOKUP_DAL DAL
        {
            get
            {
                return  EMPLOOKUP_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(EMPLOOKUP rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(EMPLOOKUP rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}