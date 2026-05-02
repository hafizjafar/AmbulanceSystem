using AmbulanceSystemConsole.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static AmbulanceSystemConsole.Models.Enums;

namespace AmbulanceSystemConsole.EmergencyService
{

    internal class Services
    {
        private List<EmergencyCase> cases = new List<EmergencyCase>();
        private List<Ambulance> _ambulances = new List<Ambulance>();

        public void CreateEmergencyCase(Patient patient, Enums.Priorities priority)
        {

            EmergencyCase emergencycase = new EmergencyCase(patient, priority);
            cases.Add(emergencycase);

        }
        public void AddAmbulance(string plate, string fullname)
        { 
            Ambulance ambulance = new Ambulance(plate, fullname);
            _ambulances.Add(ambulance);
        }

        public void AssignAmbulance(int caseNo)
        {
            var nanCase = GetCase(caseNo);
            if (nanCase != null)
            {
                if (nanCase.Status != EmergencyStatus.Created)
                {
                    Console.WriteLine("Case is not in Created status.");
                    return;
                }
                foreach (var ambulance in _ambulances)
                {
                    if (ambulance.IsAvailable)
                    {
                       nanCase.SetAmbulance(ambulance);
                        ambulance.IsAvailable=false;
                        nanCase.SetStatus(EmergencyStatus.Assigned);

                    }
                }

                
            }
            else { Console.WriteLine("There is no such a case"); }

        }
        public void StartDispatch(int caseNo)
        {
            var nanCase = GetCase(caseNo);

            if (nanCase != null)
            {
                if (nanCase.Status != EmergencyStatus.Assigned)
                {
                    Console.WriteLine("Case is not in Assigned status.");
                    return;
                }

                nanCase.SetStatus(EmergencyStatus.OnRoute);
                Console.WriteLine($"Case {caseNo} is now OnRoute.");
            }
            else
            {
                Console.WriteLine("There is no such a case.");
            }
        }

        public void CompleteCase(int caseNo)
        {
            var nanCase = GetCase(caseNo);

            if (nanCase != null)
            {
                if (nanCase.Status != EmergencyStatus.OnRoute)
                {
                    Console.WriteLine("Case is not in OnRoute status.");
                    return;
                }

                nanCase.SetStatus(EmergencyStatus.Completed);
                nanCase.Assigned.IsAvailable=true;  
                Console.WriteLine($"Case {caseNo} is now Completed.");
            }
            else
            {
                Console.WriteLine("There is no such a case.");
            }
        }

        public EmergencyCase GetCase(int caseNo)
        {
            foreach (var c in cases) 
            {
                if (c.CaseNo == caseNo) 
                {
                    return c;
                }
            }
            return null;
        }
        public void GetAllCases()
        {
            foreach (var c in cases)
            {
                Console.WriteLine($"CaseNo: {c.CaseNo} | Patient: {c.Patient.FullName} | Priority: {c.Priority} | Status: {c.Status}");
            }
        }

        public void GetCasesByStatus(EmergencyStatus status)
        {
            foreach (var c in cases)
            {
                if (c.Status == status)
                {
                    Console.WriteLine($"CaseNo: {c.CaseNo} | Patient: {c.Patient.FullName} | Priority: {c.Priority} | Status: {c.Status}");
                }
            }
        }
        public void GetHighPriorityCases()
        {
            foreach (var c in cases)
            {
                if (c.Priority == Priorities.high)
                {
                    Console.WriteLine($"CaseNo: {c.CaseNo} | Patient: {c.Patient.FullName} | Priority: {c.Priority} | Status: {c.Status}");
                }
            }
        }
        public void GetAvailableAmbulances()
        {
            foreach (var c in _ambulances)
            {
                if (c.IsAvailable)
                {
                    Console.WriteLine($"Id: {c.Id} | Plate: {c.Plate} | Driver: {c.DriverName}");
                }
            }
        }
        public void GetSystemInfo()
        {
            int totalCases = 0;
            int activeCases = 0;
            int completedCases = 0;
            int availableAmbulances = 0;

            foreach (var c in cases)
            {
                totalCases++;
                if (c.Status == EmergencyStatus.Completed)
                    completedCases++;
                else
                    activeCases++;
            }

            foreach (var a in _ambulances)
            {
                if (a.IsAvailable)
                    availableAmbulances++;
            }

            Console.WriteLine($"Total Cases: {totalCases}");
            Console.WriteLine($"Active Cases: {activeCases}");
            Console.WriteLine($"Completed Cases: {completedCases}");
            Console.WriteLine($"Available Ambulances: {availableAmbulances}");
        }
    }
}


