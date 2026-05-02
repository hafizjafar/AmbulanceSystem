using System;
using System.Collections.Generic;
using System.Text;

namespace AmbulanceSystemConsole.Models
{
    public class Enums
    {

        public enum Priorities
        {
            low=1,
            medium,
            high

        }
        public enum EmergencyStatus
        {
            Created=1,
            Assigned,
            OnRoute, 
            Completed

        }
    }
}
