using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.Entities;

namespace AJM.UserControls
{
    public partial class JobSearchUC : DevExpress.XtraEditors.XtraUserControl
    {
        public event JobSearchHandler JobSearchSelection;

        public JobSearchUC()
        {
            InitializeComponent();
        }
        public void ConfigJobSearch(List<JOB> searchJobList)
        {
            gcJobSearch.DataSource = searchJobList;
        }     
        private void gcJobSearch_DoubleClick(object sender, EventArgs e)
        {
            JOB jb = gvJobSearch.GetFocusedRow() as JOB;
            if (jb != null)
            {
                JobSearchEvents args = new JobSearchEvents();
                args.SelectedJob = jb;
                JobSearchSelection(this, args);
               // this.Hide();
            }    
        }
    }
}
