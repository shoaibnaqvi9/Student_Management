using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Student_Management.Services;

namespace Student_Management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentService service = new StudentService();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== Student Management System =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All Students");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Update Student");
                Console.WriteLine("5. Delete Student");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        service.AddStudent();
                        break;
                    case "2":
                        service.ViewStudents();
                        break;
                    case "3":
                        service.SearchStudent();
                        break;
                    case "4":
                        service.UpdateStudent();
                        break;
                    case "5":
                        service.DeleteStudent();
                        break;
                    case "6":
                        exit = true;
                        Console.WriteLine("👋 Exiting... Thank you for using the system!");
                        break;
                    default:
                        Console.WriteLine("❌ Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}