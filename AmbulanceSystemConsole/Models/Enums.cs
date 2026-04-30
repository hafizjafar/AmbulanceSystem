using System;
using System.Collections.Generic;
using System.Text;

namespace AmbulanceSystemConsole.Models
{
    public class Enums
    {

        enum Priority
        {
            low=1,
            medium,
            high

        }
        enum EmergencyStatus
        {
            Created=1,
            Assigned,
            OnRoute, 
            Completed

        }
    }
}
