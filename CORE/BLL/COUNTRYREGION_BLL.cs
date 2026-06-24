using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class COUNTRYREGION_BLL 
    {     
        private readonly static COUNTRYREGION_BLL _sngltnBLL = new COUNTRYREGION_BLL();
        
        private COUNTRYREGION_BLL()        
        {
        } 

        public static COUNTRYREGION_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public COUNTRYREGION_DAL DAL
        {
            get
            {
                return  COUNTRYREGION_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(COUNTRYREGION rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(COUNTRYREGION rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}