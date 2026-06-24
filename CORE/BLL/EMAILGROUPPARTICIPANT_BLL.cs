using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class EMAILGROUPPARTICIPANT_BLL 
    {     
        private readonly static EMAILGROUPPARTICIPANT_BLL _sngltnBLL = new EMAILGROUPPARTICIPANT_BLL();
        
        private EMAILGROUPPARTICIPANT_BLL()        
        {
        } 

        public static EMAILGROUPPARTICIPANT_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public EMAILGROUPPARTICIPANT_DAL DAL
        {
            get
            {
                return  EMAILGROUPPARTICIPANT_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(EMAILGROUPPARTICIPANT rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(EMAILGROUPPARTICIPANT rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}