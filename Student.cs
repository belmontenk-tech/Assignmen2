using System;

namespace Assignment2
{
    public class Student
    {
        public int studentID { get; set; }
        public string name { get; set; }
        public string course { get; set; }
        public double grade { get; set; }

        public Student(int studentID, string name, string course, double grade)
        {
            this.studentID = studentID;
            this.name = name;
            this.course = course;
            this.grade = grade;
        }
    }
}