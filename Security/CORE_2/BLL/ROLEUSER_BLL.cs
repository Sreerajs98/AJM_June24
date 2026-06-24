/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class ROLEUSER_BLL 
    {     
        private readonly static ROLEUSER_BLL _sngltnBLL = new ROLEUSER_BLL();
        
        private ROLEUSER_BLL()        
        {
        } 

        public static ROLEUSER_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ROLEUSER_DAL DAL
        {
            get
            {
                return  ROLEUSER_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ROLEUSER rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ROLEUSER rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}