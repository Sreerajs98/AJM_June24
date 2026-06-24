using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AJM.Entities
{
    public class REQUEST_ALERT
    {
        public REQUEST_ALERT()
        {
            PHASES_AFFECTED = new List<string>();
            JOBS_AFFECTED = new List<string>();
        }
        public int? REQUESTID { get; set; }
        public string REQUESTERNAME { get; set; }
        public string REQUESTEREMAIL { get; set; }
        public string REQUESTEDSTATUS { get; set; }
        public DateTime? REQUESTEDDATE { get; set; }
        public List<string> PHASES_AFFECTED { get; set; }
        public List<string> JOBS_AFFECTED { get; set; }
        public string PM_ENGINEEREMAIL { get; set; }
       
    }

    public class STATUS_ALERT
    {
        public STATUS_ALERT()
        {
            TARGETSOURCE = new List<string>();      
            //JOBS_AFFECTED = new List<string>();           
            //BUILDINGS_AFFECTED = new List<string>();
            //PHASES_AFFECTED = new List<string>();
        }
     
        public string NEWSTATUS { get; set; }
        public string OLDSTATUS { get; set; }
        public DateTime? ACTIONDATE { get; set; }
        public string UPDATEDBY { get; set; }
        public DateTime? UPDATEDATE { get; set; }
        public List<string> TARGETSOURCE { get; set; }
        //public string STATUSCHANGER_EMAIL { get; set; }
        public int? NEWSTATUSID { get; set; }
        public int? EmailGroupId { get; set; }
        //public string PM_ENGINEEREMAIL { get; set; }
     
        //public List<string> JOBS_AFFECTED { get; set; }        
        //public List<string> BUILDINGS_AFFECTED { get; set; }
        //public List<string> PHASES_AFFECTED { get; set; }
    }
}
