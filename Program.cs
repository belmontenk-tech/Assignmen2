using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Assignment2
{
    class Program
    {
        static void Main(string[] args)
        { string filePath = "students.txt";

            List<Student> students = new List<Student>()
            {
                new Student(101,"kelly","BSIT",89),
                new Student(102,"emata","BSCS",92),
                new Student(103,"phoeve","BSIT",75),
                new Student(104,"Ann","BSCS",85),
                new Student(105,"laila","BSIT",90)
            };

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var s in students)
                {
                    writer.WriteLine($"{s.studentID},{s.name},{s.course},{s.grade}");
                }
            }

            Console.WriteLine("students.txt created!\n");

            List<Student> studentList = new List<Student>();
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                var data = line.Split(',');

                studentList.Add(new Student(
                    int.Parse(data[0]),
                    data[1],
                    data[2],
                    double.Parse(data[3])
                ));
            }

            Console.WriteLine("Students with Grade > 85");
            var highGrades = studentList.Where(s => s.grade > 85);

            foreach (var s in highGrades)
                Console.WriteLine($"{s.name} - {s.grade}");

            Console.WriteLine();

            Console.WriteLine("Sorted by Grade (Descending)");
            var sorted = studentList.OrderByDescending(s => s.grade);

            foreach (var s in sorted)
                Console.WriteLine($"{s.name} - {s.grade}");

            Console.WriteLine();

            Console.WriteLine("Student Names Only");
            var names = studentList.Select(s => s.name);

            foreach (var name in names)
                Console.WriteLine(name);

            Console.WriteLine();

            double average = studentList.Average(s => s.grade);
            Console.WriteLine($"Average Grade: {average:F2}");

            Console.ReadKey();
        }
    }
}