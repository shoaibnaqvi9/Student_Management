using System;
using System.Linq;
using Student_Management.Models;
using System.Collections.Generic;

namespace Student_Management.Services
{
    internal class StudentService
    {
        private List<Student> students = new List<Student>();

        public void AddStudent()
        {
            try
            {
                Console.Write("Enter Roll Number: ");
                int rollNo = Convert.ToInt32(Console.ReadLine());

                if (students.Any(s => s.RollNo == rollNo))
                {
                    Console.WriteLine("❌ Student with this Roll No already exists!");
                    return;
                }

                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Department: ");
                string dept = Console.ReadLine();

                Console.Write("Enter GPA (0.0 - 4.0): ");
                double gpa = Convert.ToDouble(Console.ReadLine());

                if (gpa < 0.0 || gpa > 4.0)
                {
                    Console.WriteLine("❌ Invalid GPA. Must be between 0.0 and 4.0");
                    return;
                }

                students.Add(new Student(rollNo, name, dept, gpa));
                Console.WriteLine("✅ Student added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error: {ex.Message}");
            }
        }

        public void ViewStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("\nRollNo Name            Department     GPA");
            Console.WriteLine("---------------------------------------------");
            foreach (var s in students.OrderBy(s => s.RollNo))
                Console.WriteLine(s);
        }

        public void SearchStudent()
        {
            Console.Write("Enter Roll No or Name to search: ");
            string input = Console.ReadLine();

            var result = students.Where(s => s.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            if (results.Any())
            {
                Console.WriteLine("\nFound Students:");
                Console.WriteLine("RollNo Name            Department     GPA");
                Console.WriteLine("---------------------------------------------");
                results.ForEach(s => Console.WriteLine(s));
            }
            else
            {
                Console.WriteLine("❌ No matching student found.");
            }
        }

        public void UpdateStudent()
        {
            Console.Write("Enter Roll No to update: ");
            if (int.TryParse(Console.ReadLine(), out int rollNo))
            {
                var student = students.FirstOrDefault(s => s.RollNo == rollNo);
                if (student == null)
                {
                    Console.WriteLine("❌ Student not found.");
                    return;
                }

                Console.Write("Enter new Name (leave empty to keep current): ");
                string newName = Console.ReadLine();
                if (!string.IsNullOrEmpty(newName)) student.Name = newName;

                Console.Write("Enter new Department (leave empty to keep current): ");
                string newDept = Console.ReadLine();
                if (!string.IsNullOrEmpty(newDept)) student.Department = newDept;

                Console.Write("Enter new GPA (leave empty to keep current): ");
                string gpaInput = Console.ReadLine();
                if (!string.IsNullOrEmpty(gpaInput) && double.TryParse(gpaInput, out double newGpa))
                {
                    student.GPA = newGpa;
                }

                Console.WriteLine("✅ Student updated successfully!");
            }
            else
            {
                Console.WriteLine("❌ Invalid input.");
            }
        }

        public void DeleteStudent()
        {
            Console.Write("Enter Roll No to delete: ");
            if (int.TryParse(Console.ReadLine(), out int rollNo))
            {
                var student = students.FirstOrDefault(s => s.RollNo == rollNo);
                if (student == null)
                {
                    Console.WriteLine("❌ Student not found.");
                    return;
                }

                Console.Write("Are you sure you want to delete this student? (y/n): ");
                string confirm = Console.ReadLine();
                if (confirm?.ToLower() == "y")
                {
                    students.Remove(student);
                    Console.WriteLine("🗑️ Student deleted successfully!");
                }
            }
            else
            {
                Console.WriteLine("❌ Invalid input.");
            }
        }
    }
}