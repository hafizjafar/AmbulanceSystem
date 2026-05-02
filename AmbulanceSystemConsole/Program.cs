using AmbulanceSystemConsole.EmergencyService;
using AmbulanceSystemConsole.Models;
using System.ComponentModel.Design;
using static AmbulanceSystemConsole.Models.Enums;

namespace AmbulanceSystemConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Services service = new Services();


            service.AddAmbulance("10AA001", "Anar balajayev");
            service.AddAmbulance("10AA002", "Husein Meherremov");
            service.AddAmbulance("10AA001", "Fexri Hesenov");

            while (true)
            {
            menu:
                Console.Clear();
                Console.WriteLine("\n-------Emergency Ambulance Dispatch System ---------");
                Console.WriteLine("1. Create Emergency Case");
                Console.WriteLine("2. Assign Ambulance");
                Console.WriteLine("3. Start Dispatch");
                Console.WriteLine("4. Complete Case");
                Console.WriteLine("5. Get Case by CaseNo");
                Console.WriteLine("6. Get All Cases");
                Console.WriteLine("7. Filter by Status");
                Console.WriteLine("8. High Priority Cases");
                Console.WriteLine("9. Available Ambulances");
                Console.WriteLine("10. System Info");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.Write("Full Name: ");
                        string fullName = Console.ReadLine();
                        Console.Write("Phone Number: ");
                        string phone = Console.ReadLine();
                        Console.Write("Location: ");
                        string location = Console.ReadLine();
                        Console.Write("Priority (Low/Medium/High): ");
                        string priorityInput = Console.ReadLine();
                        try
                        {
                            Priorities priority = (Priorities)Enum.Parse(typeof(Priorities), priorityInput);
                            Patient patient = new Patient(fullName, phone, location);
                            service.CreateEmergencyCase(patient, priority);
                            Console.WriteLine("Emergency case created.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");  // prints "Invalid name" / "Invalid phone" etc.
                        }
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;

                    case "2":
                        Console.Write("Enter CaseNo: ");
                        int caseNo1 = int.Parse(Console.ReadLine());
                        service.AssignAmbulance(caseNo1);
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "3":
                        Console.Write("Enter CaseNo: ");
                        int caseNo2 = int.Parse(Console.ReadLine());
                        service.StartDispatch(caseNo2);
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;

                    case "4":
                        Console.Write("Enter CaseNo: ");
                        int caseNo3 = int.Parse(Console.ReadLine());
                        service.CompleteCase(caseNo3);
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "5":
                        Console.Write("Enter CaseNo: ");
                        int caseNo4 = int.Parse(Console.ReadLine());
                        service.GetCase(caseNo4);
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "6":
                        service.GetAllCases();
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "7":
                        Console.Write("Enter Status (Created/Assigned/OnRoute/Completed): ");
                        string statusInput = Console.ReadLine();
                        EmergencyStatus status = (EmergencyStatus)Enum.Parse(typeof(EmergencyStatus), statusInput);
                        service.GetCasesByStatus(status);
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "8":
                        service.GetHighPriorityCases();
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "9":
                        service.GetAvailableAmbulances();
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "10":
                        service.GetSystemInfo();
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;
                    case "0":
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("press enter to go back to menu");
                        Console.ReadLine();
                        goto menu;

                }

                
            }
        }
    }
}
