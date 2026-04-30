using System;
using System.Collections.Generic;
using System.Text;

namespace AmbulanceSystemConsole.Models
{
    internal class EmergencyCase
    {
       static int _caseNo;
        public string  CaseNo { get;  private set; }
        public Patient patient { get; private set; }
        public string Priority { get; private set; }
        public string Status { get; private set; }
        public Ambulance Assigned { get; private set; }

    }
}
