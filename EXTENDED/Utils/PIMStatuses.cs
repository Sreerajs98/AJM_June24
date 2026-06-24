using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AJM.Utils
{
   
    public enum EstProcessStatus
    {
        UnAssigned, Quote_Entered, Quote_InProgress, Quote_OnHold, Quote_Cancelled, Quote_Finished
    }
    public enum InquiryTypes
    {
        MTO, PEB, UNKNOWN
    }
    public enum FinanceStatuses
    {
        PC = 19,
        SC = 20,
        SPC = 21,
        SSC = 22,
        SPPC = 23,
        SPSC = 24
    }
    public enum EmpTypes
    {
        SaleEngineer,
        EstimationEngineer,
        PMDEngineer,
        SalesManager
    }
    public enum OfficeTypes
    {
        Regional_Office,
        Sales_Office
    }
   
    public enum ProcessingStatuses
    {
        Ready,       
        StatusChangeApprovalAwaited,
        OnHold
    }

    public enum Activities
    {
        JobEntry = 1,
        Approval =2,
        RAD_AsIs=3,
        RAD_AsNoted=4,
        RAD_ResubmitReq=5,        
        Detailing=6,
        Fabrication=9,
        Shipping=10,
        Misc =11
    }
    public enum ActivityActions
    {
        Scheduled=1,  
        Started =2 ,        
        Completed=3,
        Released = 4,
        Requested = 5,
        OnHold=6,
        SentOut=7,
        Other
    }
    public enum ActionStatuses
    {
        JIE=1,
        AIC=2,
        AOH=3,
        CAN=4,
        DOH=5,
        FOH=6,
        SOH=7,
        AIP=8,
        OFA=9,
        DIP=10,
        DIC=11,
        FIP=12,
        FIC=13,
        WFM=14,
        SIP=15,
        SIC=16,
        CAF=17,

        EIP = 25,
        EIC = 26,
      
    }
    public enum Departments
    {
        SAL,
        EST,
        PMD,
        ENG,
        FIN,
        PPD,
        SHP,
        MULTI
    }
    public enum SourceTypes
    {
        Quote,
        Job,
        Building,
        Phase,
        Other
    }

    public enum DOC_Statuses
    {
        Added,
        Deleted,
        Modified,
        Obsolete
    }

    public enum Quote_Statuses
    {
        UnConfirmed,
        Confirmed,
        Cancelled,
        Revised
    }

    public enum Req_Statuses
    {
        Requested,
        ApprovalAwaited,
        InProgress,
        Completed, 
        Closed,
        OnHold,
        Cancelled,
        Obsolete
    }

    public enum Approval_Statuses
    {
        NotApplicable,     
        ApprovalAwaited,
        ApprovalInprogress,
        Approved,
        Rejected,   
        Obsolete,
        Cancelled
    }

}
