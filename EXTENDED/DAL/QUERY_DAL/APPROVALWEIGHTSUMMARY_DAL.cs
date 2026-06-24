
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class APPROVALWEIGHTSUMMARY_DAL
     {
        public List<APPROVALWEIGHTSUMMARY> GetAPPROVALWEIGHTSUMMARY(int? rwfTransId)
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
                                        SELECT  ph.BuildingCode
                                        ,ph.PhaseCode
                                        ,ph.PhaseRevision
                                        ,ph.EstimatedWeight
                                        ,pheng.BOMWeight
                                        FROM  WorkflowTrans rwfTrans
                                        Left join Request req on rwfTrans.ReqId = req.Id
                                        Left join RequestDetails reqDtl on req.Id = reqDtl.RequestId
                                        Left join Phases ph on ph.PhaseCode = reqDtl.TargetPhaseCode and ph.PhaseRevision = reqDtl.TargetPhaseRev
                                        LEFT JOIN PhaseEngInfo pheng ON ph.PhaseCode = pheng.PhaseCode
                                        AND ph.PhaseRevision = pheng.PhaseEngRev
                                        WHERE rwfTrans.Id = " + rwfTransId;  
                return APPROVALWEIGHTSUMMARY_DAL.Extract_Reader(cmd);
            }
        }      
    }
}
