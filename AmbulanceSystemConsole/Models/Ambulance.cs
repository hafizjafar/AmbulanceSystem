using System;
using System.Collections.Generic;
using System.Text;

namespace AmbulanceSystemConsole.Models
{
    internal class Ambulance
    {
        static int _id = 1000;

        public Ambulance( string plate, string driverName, bool isAvailable)
        {
            _id++;
            Id = _id;
            Plate = plate;
            DriverName = driverName;
            IsAvailable = isAvailable;
        }

        public int Id { get; private set; }
        public string Plate { get; private set; }
        public string DriverName { get; private set; }
        public bool IsAvailable { get; private set; }

    }
}
