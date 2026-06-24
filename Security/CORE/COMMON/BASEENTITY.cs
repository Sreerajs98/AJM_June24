
// Raz Muhammad Afridi Framework Version : ORM_2018_V6_1.00
// Last Generation Date : 1/29/2023 9:05:31 PM

using System;
using System.ComponentModel;
using Securities.UtilityClasses;

namespace Securities.DataAccessLogic
{
   public abstract class BASEENTITY : INotifyPropertyChanged
    {
        private bool _suspendNotifications;
        private RECORDSTATE _currentState;
        public event PropertyChangedEventHandler PropertyChanged;

        protected BASEENTITY()
        {
            SuspendNotifications = false;
            CurrentState = RECORDSTATE.Record_UnChanged;
        }
        
        public RECORDSTATE CurrentState
        {
            get
            { return _currentState; }
            set
            {
                if (!value.Equals(_currentState))
                {
                    _currentState = value;
                    NotifyPropertyChanged("CurrentState");
                }
            }
        }
        public bool SuspendNotifications
        {
            get { return _suspendNotifications; }
            set { _suspendNotifications = value; }
        }

        protected void NotifyPropertyChanged(String propertyName)
        {
            if (!SuspendNotifications)
            {
                if (PropertyChanged != null)
                {
                    if (CurrentState != RECORDSTATE.Record_Added && CurrentState != RECORDSTATE.Record_Deleted)
                    {
                        if (propertyName != "CurrentState")
                            CurrentState = RECORDSTATE.Record_Updated;
                    }
                    PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }
        public void MarkDeleted()
        {
            this.CurrentState = RECORDSTATE.Record_Deleted;
        }
        public void MarkInserted()
        {
            this.CurrentState = RECORDSTATE.Record_Added;
        }
        public void MarkUpdated()
        {
            this.CurrentState = RECORDSTATE.Record_Updated;
        }

        public bool IsAdded
        {
            get
            {
                if (this.CurrentState == RECORDSTATE.Record_Added)
                    return true;
                else
                    return false;
            }
        }
        public bool IsUpdated
        {
            get
            {
                if (this.CurrentState == RECORDSTATE.Record_Updated)
                    return true;
                else
                    return false;
            }
        }
        public bool IsDeleted
        {
            get
            {
                if (this.CurrentState == RECORDSTATE.Record_Deleted)
                    return true;
                else
                    return false;
            }
        }
        public bool IsUnChanged
        {
            get
            {
                if (this.CurrentState == RECORDSTATE.Record_UnChanged)
                    return true;
                else
                    return false;
            }
        }
        
    }
}
