using System;
using System.Collections.Generic;
using System.Text;

namespace Securities.BLL
{
    public delegate void LabourChargesEnteredHandler(object sender, LabourChargesEventArg e);

    public class LabourChargesEventArg : EventArgs
    {
        private bool _isLabourChargesEntered;

        public bool IsLabourChargesEntered
        {
            get { return _isLabourChargesEntered; }
            set { _isLabourChargesEntered = value; }
        }

    }
    public delegate void SelectionNotificationHandler(object sender, SelectionEventArgs e);

    public class SelectionEventArgs : EventArgs
    {
        private object _selectedObject;

        public object SelectedObject
        {
            get { return _selectedObject; }
            set { _selectedObject = value; }
        }

    }
}
