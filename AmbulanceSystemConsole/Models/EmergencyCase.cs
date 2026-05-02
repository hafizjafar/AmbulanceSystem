using System;
using System.Collections.Generic;
using System.Text;
using static AmbulanceSystemConsole.Models.Enums;

namespace AmbulanceSystemConsole.Models
{
    internal class EmergencyCase
    {
       
        public int  CaseNo { get;  private set; }
        public Patient Patient { get; private set; }
        public Enums.Priorities Priority { get; private set; }
        public Enums.EmergencyStatus Status { get; private set; }
        public Ambulance Assigned { get; private set; }

        public EmergencyCase(Patient patient, Enums.Priorities priority) {
            CaseNo=Helpers.Helper.GenerateCaseNo();
            Patient=patient;
            Priority=priority;
            Status= EmergencyStatus.Created;
            Assigned=null;

        }
        
        public void SetAmbulance(Ambulance ambulance)
        {
            Assigned = ambulance;
        }
        
        public void SetStatus(EmergencyStatus status)
        {
            Status = status;
        }
        public void SetAvaiilable(bool avaiilable) { }

    }
}
