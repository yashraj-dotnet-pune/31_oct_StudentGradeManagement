using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGradeManagement
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Dictionary<string, int> Grades { get; set; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public Student(int id, string name)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        // Returns average as double; returns null if no grades
        public double? CalculateAverage()
        {
            if (Grades == null || Grades.Count == 0)
                return null;

            // average computed precisely
            double sum = Grades.Values.Sum();
            return sum / Grades.Count;
        }

        // Helper to get formatted average string
        public string GetAverageDisplay()
        {
            var avg = CalculateAverage();
            return avg.HasValue ? avg.Value.ToString("0.00") : "N/A";
        }
    }
}
