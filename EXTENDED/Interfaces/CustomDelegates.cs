using AJM.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AJM.Extended.Interfaces
{
    public delegate void PhaseStatusChangeHandler(PhaseStatusChangeEventArgs e);

    public class PhaseStatusChangeEventArgs : EventArgs
    {
        public  ISourceInfo  UpdatedSourceInfo { get; set; }
    }

    public class EventsBroadCaster
    {
        public static event PhaseStatusChangeHandler PhaseStatusChanged;

        public static void RaisePhaseStatusChangeEvent(ISourceInfo updatedSource)
        {
            if (PhaseStatusChanged != null)
            {
                if (updatedSource is BUILDING)
                  updatedSource =  AJM.BusinessLogicLayer.BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(updatedSource.SourceCode);
                else
                    if(updatedSource is PHASE)
                        updatedSource = AJM.BusinessLogicLayer.PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(updatedSource.SourceCode);

                PhaseStatusChangeEventArgs args = new PhaseStatusChangeEventArgs();
                args.UpdatedSourceInfo = updatedSource;
                PhaseStatusChanged(args);
            }
        }
    }
}
