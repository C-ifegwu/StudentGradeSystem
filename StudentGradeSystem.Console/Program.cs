using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGradeSystem.ConsoleApp
{
    // Technical Requirement: Use structs or enums where applicable
    public enum GradeCategory
    {
        Excellent,
        Good,
        Satisfactory,
        Poor,
        Fail
    }

    class Program
    {
        // Functional Requirement: Add the student's name and grade to a Dictionary<string, int>
        private static Dictionary<string, int> studentGrades = new Dictionary<string, int>();

        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddStudent();
                            break;
                        case "2":
                            DisplayAllStudents();
                            break;
                        case "3":
                            SearchStudent();
                            break;
                        case "4":
                            CalculateAverage();
                            break;
                        case "5":
                            DisplayMaxMinGrades();
                            break;
                        case "6":
                            exit = true;
                            Console.WriteLine("Exiting program. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // Technical Requirement: Apply exception handling to ensure your program handles errors gracefully
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("=== Student Grade Management System ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Display All Students");
            Console.WriteLine("3. Search for a Student");
            Console.WriteLine("4. Calculate Average Grade");
            Console.WriteLine("5. Find Highest and Lowest Grades");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice: ");
        }

        static void AddStudent()
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error: Student name cannot be empty.");
                return;
            }

            Console.Write("Enter student grade (0-100): ");
            // Error Handling: Invalid input for grade entries
            if (!int.TryParse(Console.ReadLine(), out int grade) || grade < 0 || grade > 100)
            {
                Console.WriteLine("Error: Invalid grade entry. Please enter a number between 0 and 100.");
                return;
            }

            if (studentGrades.ContainsKey(name))
            {
                Console.WriteLine($"Student '{name}' already exists. Updating grade.");
                studentGrades[name] = grade;
            }
            else
            {
                studentGrades.Add(name, grade);
                Console.WriteLine($"Student '{name}' added successfully.");
            }
        }

        static void DisplayAllStudents()
        {
            if (studentGrades.Count == 0)
            {
                Console.WriteLine("No student records found.");
                return;
            }

            Console.WriteLine("\n--- Student Records ---");
            foreach (var student in studentGrades)
            {
                GradeCategory category = GetGradeCategory(student.Value);
                Console.WriteLine($"Name: {student.Key,-15} | Grade: {student.Value,3} | Category: {category}");
            }
        }

        static void SearchStudent()
        {
            Console.Write("Enter student name to search: ");
            string name = Console.ReadLine() ?? "";

            // Error Handling: Searching for a student that does not exist
            if (studentGrades.TryGetValue(name, out int grade))
            {
                GradeCategory category = GetGradeCategory(grade);
                Console.WriteLine($"Found: {name} - Grade: {grade} ({category})");
            }
            else
            {
                Console.WriteLine($"Error: Student '{name}' not found.");
            }
        }

        static void CalculateAverage()
        {
            if (studentGrades.Count == 0)
            {
                Console.WriteLine("Error: No grades available to calculate average.");
                return;
            }

            double average = studentGrades.Values.Average();
            Console.WriteLine($"Average Grade: {average:F2}");
        }

        static void DisplayMaxMinGrades()
        {
            if (studentGrades.Count == 0)
            {
                Console.WriteLine("Error: No student records available.");
                return;
            }

            // Functional Requirement: Use the Max() and Min() functions on the dictionary’s values
            int maxGrade = studentGrades.Values.Max();
            int minGrade = studentGrades.Values.Min();

            Console.WriteLine($"Highest Grade: {maxGrade}");
            Console.WriteLine($"Lowest Grade: {minGrade}");

            // Find names of students with max/min grades
            var topStudents = studentGrades.Where(x => x.Value == maxGrade).Select(x => x.Key);
            var bottomStudents = studentGrades.Where(x => x.Value == minGrade).Select(x => x.Key);

            Console.WriteLine($"Top Student(s): {string.Join(", ", topStudents)}");
            Console.WriteLine($"Bottom Student(s): {string.Join(", ", bottomStudents)}");
        }

        static GradeCategory GetGradeCategory(int grade)
        {
            if (grade >= 90) return GradeCategory.Excellent;
            if (grade >= 80) return GradeCategory.Good;
            if (grade >= 70) return GradeCategory.Satisfactory;
            if (grade >= 60) return GradeCategory.Poor;
            return GradeCategory.Fail;
        }
    }
}
