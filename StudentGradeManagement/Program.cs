using System;
using System.Collections.Generic;
using System.Linq;
using StudentGradeManagement;

namespace StudentGradeManagement
{
    class Program
    {
        static List<Student> students = new List<Student>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.Title = "Student Grade Management System";
            SeedSampleData(); // optional, remove if you want to start empty
            RunMenu();
        }

        static void RunMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Student Grade Management ===");
                Console.WriteLine("1. Add new student");
                Console.WriteLine("2. Add / Update grades for a student");
                Console.WriteLine("3. View all students with averages");
                Console.WriteLine("4. Display top 3 students by average");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option (1-5): ");

                var input = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        AddOrUpdateGrades();
                        break;
                    case "3":
                        ViewAllStudents();
                        break;
                    case "4":
                        DisplayTop3();
                        break;
                    case "5":
                        Console.WriteLine("Exiting... Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        static void AddStudent()
        {
            Console.Write("Enter student name: ");
            var name = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            var student = new Student(nextId++, name);
            students.Add(student);
            Console.WriteLine($"Student added with Id = {student.Id}");
        }

        static Student? FindStudentByIdOrName()
        {
            Console.Write("Enter student Id or Name: ");
            var key = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(key))
            {
                Console.WriteLine("Input empty.");
                return null;
            }

            // try id first
            if (int.TryParse(key, out int id))
            {
                var s = students.FirstOrDefault(st => st.Id == id);
                if (s == null) Console.WriteLine($"No student found with Id {id}");
                return s;
            }

            var byName = students.FirstOrDefault(st => string.Equals(st.Name, key, StringComparison.OrdinalIgnoreCase));
            if (byName == null)
                Console.WriteLine($"No student found with name \"{key}\"");

            return byName;
        }

        static void AddOrUpdateGrades()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students available. Add students first.");
                return;
            }

            var student = FindStudentByIdOrName();
            if (student == null) return;

            Console.WriteLine($"Student: {student.Id} - {student.Name}");
            Console.WriteLine("Enter subjects and marks. Type 'done' when finished.");

            while (true)
            {
                Console.Write("Subject (or 'done'): ");
                var subject = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(subject)) { Console.WriteLine("Subject cannot be empty."); continue; }
                if (subject.Equals("done", StringComparison.OrdinalIgnoreCase)) break;

                Console.Write($"Marks for {subject} (0-100): ");
                var markText = Console.ReadLine()?.Trim();
                if (!int.TryParse(markText, out int marks) || marks < 0 || marks > 100)
                {
                    Console.WriteLine("Invalid marks. Please enter integer between 0 and 100.");
                    continue;
                }

                if (student.Grades.ContainsKey(subject))
                {
                    student.Grades[subject] = marks;
                    Console.WriteLine($"Updated {subject} = {marks}");
                }
                else
                {
                    student.Grades.Add(subject, marks);
                    Console.WriteLine($"Added {subject} = {marks}");
                }
            }

            Console.WriteLine($"Finished updating grades for {student.Name}. Average: {student.GetAverageDisplay()}");
        }

        static void ViewAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students to display.");
                return;
            }

            Console.WriteLine("Id\tName\t\tAverage\t\tSubjects");
            Console.WriteLine("------------------------------------------------------------");
            foreach (var s in students)
            {
                var subjects = s.Grades.Count == 0 ? "No grades" : string.Join(", ", s.Grades.Select(kv => $"{kv.Key}:{kv.Value}"));
                Console.WriteLine($"{s.Id}\t{s.Name}\t\t{s.GetAverageDisplay()}\t\t{subjects}");
            }
        }

        static void DisplayTop3()
        {
            var withAvg = students
                .Select(s => new { Student = s, Avg = s.CalculateAverage() })
                .Where(x => x.Avg.HasValue)
                .OrderByDescending(x => x.Avg.Value)
                .ThenBy(x => x.Student.Name)
                .Take(3)
                .ToList();

            if (withAvg.Count == 0)
            {
                Console.WriteLine("No students with grades to rank.");
                return;
            }

            Console.WriteLine("Top students by average:");
            int rank = 1;
            foreach (var x in withAvg)
            {
                Console.WriteLine($"{rank}. {x.Student.Name} (Id: {x.Student.Id}) - Average: {x.Avg.Value:0.00}");
                rank++;
            }
        }

        static void SeedSampleData()
        {
            // optional sample data to make testing faster
            var s1 = new Student(nextId++, "Alice");
            s1.Grades.Add("Math", 92);
            s1.Grades.Add("Physics", 88);

            var s2 = new Student(nextId++, "Bob");
            s2.Grades.Add("Math", 75);
            s2.Grades.Add("English", 80);

            var s3 = new Student(nextId++, "Charlie");
            s3.Grades.Add("History", 95);
            s3.Grades.Add("Math", 89);

            students.AddRange(new[] { s1, s2, s3 });
        }
    }
}
