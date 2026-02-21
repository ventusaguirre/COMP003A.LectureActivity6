using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace COMP003A.LectureActivity6
{
    public class Student
    {
        public string Name;
        public int Age;

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}\n");
        }
    }
}
