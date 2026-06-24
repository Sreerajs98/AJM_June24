/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ADDRESS_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

//        public ADDRESS SelectByFK_PartyId(int? inpPartyId)
//        {
//            string query = @"   select ad.* from addresses ad , Partys vdr
//                                where vdr.AddressId = ad.Id
//                                and vdr.id = @inpPartyId";
//            SqlCommand cmd = new SqlCommand(query);
//            cmd.Parameters.AddWithValue("@inpPartyId", inpPartyId);
//            ValidateParameters(cmd.Parameters);
//            var results = SelectByCommand(cmd, DAL_MGR.CommonSession);
//            if (results.Count > 0)
//                return results[0];
//            else
//                return null;
//        }
       
        #endregion       
       
    }
}
