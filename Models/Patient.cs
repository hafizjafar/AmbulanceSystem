using AmbulanceSystemConsole.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmbulanceSystemConsole.Models
{
    internal class Patient : Helper
    {
        static int _id = 1000;

        public int Id { get; private set; }
        public string FullName { get; private set; }
        public string PhoneNum { get; private set; }
        public string Location { get; private set; }

        public Patient(string FullName, string PhoneNum, string Location)
        {

            if (!Helper.CheckFullName(FullName))
            { throw new Exception("Invalid name"); }

            if (!Helper.CheckNum(PhoneNum))
            { throw new Exception("Invalid phone"); }

            if (!Helper.CheckLocation(Location))
            { throw new Exception("Invalid location"); }
            _id++;
            Id = _id;
            this.FullName = FullName;
            this.PhoneNum = PhoneNum;
            this.Location = Location;



        }
    }
}
