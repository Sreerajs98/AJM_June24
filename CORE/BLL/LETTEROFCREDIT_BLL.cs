using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class LETTEROFCREDIT_BLL 
    {     
        private readonly static LETTEROFCREDIT_BLL _sngltnBLL = new LETTEROFCREDIT_BLL();
        
        private LETTEROFCREDIT_BLL()        
        {
        } 

        public static LETTEROFCREDIT_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public LETTEROFCREDIT_DAL DAL
        {
            get
            {
                return  LETTEROFCREDIT_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(LETTEROFCREDIT rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(LETTEROFCREDIT rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}