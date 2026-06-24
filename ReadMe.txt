using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM
{
   * : Requestor of Status Change should be alerted on each approval.
   * : PM Engineer should get notification of each status change.
   * : Requested Status and Approval State should be shown to PMD user.
   * : post phase creation needs restart of application.
   * : Estimation Id should be introduced.

}



Email Status : true
Constring : pointing to right
Landing Page : TEST VERSION BUTTON.
Send_BulkEmail Email Recipients
check program.cs is running accurate form.



delete job script if inncase really needed.
------------------------------------------
CREATE PROCEDURE dbo.DeleteJobCompletely
    @JobCode VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Guard clause: do nothing if JobCode is NULL or empty
    IF @JobCode IS NULL OR LTRIM(RTRIM(@JobCode)) = ''
        RETURN;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Clear references in Inquiries
        UPDATE Inquiries
        SET ConvertedToJobCode = NULL
        WHERE ConvertedToJobCode = @JobCode;

        -- Delete job-level data
        DELETE FROM Jobs WHERE JobCode = @JobCode;
        DELETE FROM JobEngInfo WHERE JobCode = @JobCode;
        DELETE FROM JobFinInfo WHERE JobCode = @JobCode;
        DELETE FROM JobPMDInfo WHERE JobCode = @JobCode;
        DELETE FROM JobPPDInfo WHERE JobCode = @JobCode;
        DELETE FROM JobShpInfo WHERE JobCode = @JobCode;

        -- Delete building-level data
        DELETE FROM Buildings WHERE JobCode = @JobCode;
        DELETE FROM BuildingENGInfo WHERE BuildingCode LIKE (@JobCode + '%');
        DELETE FROM BuildingPMDInfo WHERE BuildingCode LIKE (@JobCode + '%');
        DELETE FROM Phases WHERE BuildingCode LIKE (@JobCode + '%');
        DELETE FROM ActivityPlans WHERE SourceCode LIKE (@JobCode + '%');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO
