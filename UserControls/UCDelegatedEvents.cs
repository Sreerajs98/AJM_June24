using AJM.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AJM.UserControls
{
   

    public delegate void JobSearchHandler(object sender, JobSearchEvents e);

    public class JobSearchEvents : EventArgs
    {
        public JOB SelectedJob { get; set; }
    }

    public delegate void BuildingSearchHandler(object sender, BuildingSearchEvents e);

    public class BuildingSearchEvents : EventArgs
    {
        public BUILDING SelectedBuilding { get; set; }
    }

    public delegate void PhaseSearchHandler(object sender, PhaseSearchEvents e);

    public class PhaseSearchEvents : EventArgs
    {
        public PHASE SelectedPhase { get; set; }
    }

    public delegate void ActivityPlanUpdatesHandler(object sender, EventArgs e);


   


}
