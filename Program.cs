using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Triage_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] symptoms = new string[5];

            Console.Write("Enter Symptoms for 5 patient:");
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter Patient #{i + 1} symptoms: ");
                symptoms[i] = Console.ReadLine();
            }
            Console.WriteLine("\nDepartment Assignment:");
            for (int i = 0; i < symptoms.Length; i++)
            {
                string symptom = symptoms[i];
                switch (symptom.ToLower().Trim())
                {
                    case "fever":
                    case "cough":
                        Console.WriteLine($"Patient #{i + 1} General Medicine Department.");
                        break;
                    case "injury":
                    case "burn":
                        Console.WriteLine($"Patient #{i + 1} Emergency Department.");
                        break;

                    default:
                        Console.WriteLine($"Patient #{i + 1} Refer to Specialist.");
                        break;
                }
            }
        }
    }
}
