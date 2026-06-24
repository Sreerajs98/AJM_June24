using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class WORKFLOWTRAN_BLL 
    {     
        private readonly static WORKFLOWTRAN_BLL _sngltnBLL = new WORKFLOWTRAN_BLL();
        
        private WORKFLOWTRAN_BLL()        
        {
        } 

        public static WORKFLOWTRAN_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public WORKFLOWTRAN_DAL DAL
        {
            get
            {
                return  WORKFLOWTRAN_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(WORKFLOWTRAN rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(WORKFLOWTRAN rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}