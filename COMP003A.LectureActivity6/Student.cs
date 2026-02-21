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
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }
}
/* Each student object has its own data because objects each control their own data and behavior.
 * 
 * Main does not need to know how DisplayInfo works because DisplayInfo is already defined within 
 * the Student class file. Main is simply calling the method DisplayInfo to perform what it has 
 * been programmed to do.
 * 
 * This program demonstrates how the concept of encapsulation can contribute to clearer code and
 * simpler debugging processes. The objects student1 and student2 are in control of their own data,
 * limiting overall access unless performed through the methods defined in the Student class.
 */