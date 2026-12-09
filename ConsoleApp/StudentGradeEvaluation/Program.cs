using StudentGradeEvaluation;
using System;

namespace StudentGradeEvaluator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string repeatChoice;

            do
            {
                Console.Clear();
                Console.WriteLine("--- Student Grade Evaluation System ---\n");

                Student student = new Student();

                // Validate Student Name (prevents blank or whitespace-only names)
                Console.Write("Enter Student's Full Name: ");
                string nameInput = Console.ReadLine() ?? "";
                while (string.IsNullOrWhiteSpace(nameInput))
                {
                    Console.Write("Name cannot be blank. Enter Student's Full Name: ");
                    nameInput = Console.ReadLine() ?? "";
                }
                student.StudentName = nameInput.Trim();

                // Validate Grades (numeric and within 0 to 100)
                student.Quiz = GetValidGrade("Enter Quiz Grade (0-100): ");
                student.Midterm = GetValidGrade("Enter Midterm Exam Grade (0-100): ");
                student.FinalExam = GetValidGrade("Enter Final Exam Grade (0-100): ");

                double finalGrade = student.ComputeFinalGrade();
                string standing = student.AcademicStanding();
                string status = student.Status();

                Console.WriteLine("\n--- Evaluation Result ---");
                Console.WriteLine($"Student Name      : {student.StudentName}");
                Console.WriteLine($"Final Grade       : {finalGrade:F2}");
                Console.WriteLine($"Academic Standing : {standing}");
                Console.WriteLine($"Status            : {status}");

                Console.Write("\nWould you like to evaluate another student? (Y/N): ");
                repeatChoice = (Console.ReadLine() ?? "").Trim().ToUpper();

            } while (repeatChoice == "Y" || repeatChoice == "YES");

            Console.WriteLine("\nProgram ended. Press any key to close...");
            Console.ReadKey();
        }

        static double GetValidGrade(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out double grade) && grade >= 0 && grade <= 100)
                {
                    return grade;
                }

                Console.WriteLine("Invalid input. Please enter a numeric grade between 0 and 100.");
            }
        }
    }
}