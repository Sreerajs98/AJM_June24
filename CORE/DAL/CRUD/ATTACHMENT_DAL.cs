/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:20 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class ATTACHMENT_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static ATTACHMENT_DAL _singletonInstance = new ATTACHMENT_DAL();
        
        private ATTACHMENT_DAL ()
        {
        }
        
        public static ATTACHMENT_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(ATTACHMENT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Attachments(Caption,Description,DocTypeId,OrigionalFileName,GeneratedFileName,DestinPathRelative,DocVersion,DocStatus,SourceType,SourceCode,SourceRev,Attribute1,Attribute2,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpCaption,@inpDescription,@inpDocTypeId,@inpOrigionalFileName,@inpGeneratedFileName,@inpDestinPathRelative,@inpDocVersion,@inpDocStatus,@inpSourceType,@inpSourceCode,@inpSourceRev,@inpAttribute1,@inpAttribute2,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpCaption",rec.CAPTION);
			cmd.Parameters.AddWithValue("@inpDescription",rec.DESCRIPTION);
			cmd.Parameters.AddWithValue("@inpDocTypeId",rec.DOCTYPEID);
			cmd.Parameters.AddWithValue("@inpOrigionalFileName",rec.ORIGIONALFILENAME);
			cmd.Parameters.AddWithValue("@inpGeneratedFileName",rec.GENERATEDFILENAME);
			cmd.Parameters.AddWithValue("@inpDestinPathRelative",rec.DESTINPATHRELATIVE);
			cmd.Parameters.AddWithValue("@inpDocVersion",rec.DOCVERSION);
			cmd.Parameters.AddWithValue("@inpDocStatus",rec.DOCSTATUS);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpSourceCode",rec.SOURCECODE);
			cmd.Parameters.AddWithValue("@inpSourceRev",rec.SOURCEREV);
			cmd.Parameters.AddWithValue("@inpAttribute1",rec.ATTRIBUTE1);
			cmd.Parameters.AddWithValue("@inpAttribute2",rec.ATTRIBUTE2);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(ATTACHMENT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Attachments
									 Set Caption= @inpCaption , Description= @inpDescription , DocTypeId= @inpDocTypeId , OrigionalFileName= @inpOrigionalFileName , GeneratedFileName= @inpGeneratedFileName , DestinPathRelative= @inpDestinPathRelative , DocVersion= @inpDocVersion , DocStatus= @inpDocStatus , SourceType= @inpSourceType , SourceCode= @inpSourceCode , SourceRev= @inpSourceRev , Attribute1= @inpAttribute1 , Attribute2= @inpAttribute2 , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpCaption",rec.CAPTION);
			cmd.Parameters.AddWithValue("@inpDescription",rec.DESCRIPTION);
			cmd.Parameters.AddWithValue("@inpDocTypeId",rec.DOCTYPEID);
			cmd.Parameters.AddWithValue("@inpOrigionalFileName",rec.ORIGIONALFILENAME);
			cmd.Parameters.AddWithValue("@inpGeneratedFileName",rec.GENERATEDFILENAME);
			cmd.Parameters.AddWithValue("@inpDestinPathRelative",rec.DESTINPATHRELATIVE);
			cmd.Parameters.AddWithValue("@inpDocVersion",rec.DOCVERSION);
			cmd.Parameters.AddWithValue("@inpDocStatus",rec.DOCSTATUS);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpSourceCode",rec.SOURCECODE);
			cmd.Parameters.AddWithValue("@inpSourceRev",rec.SOURCEREV);
			cmd.Parameters.AddWithValue("@inpAttribute1",rec.ATTRIBUTE1);
			cmd.Parameters.AddWithValue("@inpAttribute2",rec.ATTRIBUTE2);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(ATTACHMENT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Attachments Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(ATTACHMENT rec ,DAL_MGR session)
        {
            int RowsAffected = 0;
            try
            {
                using (SqlCommand cmd = session.CreateCommand())
                {
                    if (rec.CurrentState == RECORDSTATE.Record_Added)
                        RowsAffected = Insert(rec, cmd);
                    else
                        if (rec.CurrentState == RECORDSTATE.Record_Deleted)
                            RowsAffected = Delete(rec, cmd);
                        else
                            if (rec.CurrentState == RECORDSTATE.Record_Updated)
                                RowsAffected = Update(rec, cmd);
                            else
                                throw (new ApplicationException("No Changes Found to Save"));
                                
                    // rec.CurrentState = RECORDSTATE.Record_UnChanged;
                }
            }
            catch (Exception ee)
            {
                session.Rollback();
                session.LogDataAccessErrors(ee);
                throw ee;
            }
            return RowsAffected;
        }       
    }
}
