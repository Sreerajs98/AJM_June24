using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class INQUIRY_BLL 
    {     
        private readonly static INQUIRY_BLL _sngltnBLL = new INQUIRY_BLL();
        
        private INQUIRY_BLL()        
        {
        } 

        public static INQUIRY_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public INQUIRY_DAL DAL
        {
            get
            {
                return  INQUIRY_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(INQUIRY rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(INQUIRY rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}