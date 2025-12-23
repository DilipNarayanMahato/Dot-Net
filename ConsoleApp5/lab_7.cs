using System;
using System.Linq;
using System.Collections.Generic;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class lab7
{
    public void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Name = "Alice", Age = 21 },
            new Student { Name = "Bob", Age = 22 },
            new Student { Name = "Charlie", Age = 18 }
        };

        // Calculate average age
        double avgAge = students.Average(s => s.Age);

        // Get students above average age
        var aboveAvg = students.Where(s => s.Age > avgAge).Select(s => s.Name);

        Console.WriteLine("Students above average age: " + string.Join(", ", aboveAvg));
    }
}