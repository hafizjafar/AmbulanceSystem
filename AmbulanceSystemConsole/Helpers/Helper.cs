using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AmbulanceSystemConsole.Helpers
{
    public class Helper
    {
        private static int _id = 1000;
        public static bool CheckFullName(string fullname)
        {
            if (fullname.Length < 5) { return false; }
            else
            {
                return true;
            }

        }
        public static bool CheckNum(string number)
        {
            if (number.Length < 10 || number.Length > 15) { return false; }
            foreach (char c in number)
            {

                if (char.IsLetter(c))
                {

                    return false;
                   
                }
                
            }

            
            
                return true;
            

        }
        public static bool CheckLocation(string location)
        {
            if (location.Length < 10) { return false; }
            else
            {
                return true;
            }

        }
        public static int GenerateCaseNo() 
        {
            _id++;
            

            return _id;
        
        
       }
    }


}
