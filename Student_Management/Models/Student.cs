using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Student_Management.Models
{
    internal class Student
    {
        public int RollNo { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public double GPA { get; set; }

        public Student(int rollNo, string name, string department, double gpa)
        {
            RollNo = rollNo;
            Name = name;
            Department = department;
            GPA = gpa;
        }

        public override string ToString()
        {
            return $"{RollNo,-5} {Name,-15} {Department,-15} {GPA,-5}";
        }
    }
}