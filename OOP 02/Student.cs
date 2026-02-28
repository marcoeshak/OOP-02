using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace OOP_02
{
    internal class Student
    {
        public static int TotalStudents = 0;
        public string Name { get; set; }
        public int Id { get; set; }

        public Student(string name)
        {
            TotalStudents++;
            Id = TotalStudents;
            Name = name;
        }
    }
}
