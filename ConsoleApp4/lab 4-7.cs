using System;

namespace StudentManagementSystem
{
    public class Student
    {
        // Properties (some nullable)
        public string FullName { get; set; }
        public string? Course { get; set; }
        public string? Subject { get; set; }
        public string? University { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        // Constructor
        public Student(string fullName)
        {
            FullName = fullName;
        }

        // Method to display student info
        public void DisplayInfo()
        {
            Console.WriteLine("\n--- Student Details ---");
            Console.WriteLine($"Name:       {FullName}");
            Console.WriteLine($"Course:     {Course ?? "N/A"}");
            Console.WriteLine($"Subject:    {Subject ?? "N/A"}");
            Console.WriteLine($"University: {University ?? "N/A"}");
            Console.WriteLine($"Email:      {Email ?? "N/A"}");
            Console.WriteLine($"Phone:      {Phone ?? "N/A"}");
        }
    }
}