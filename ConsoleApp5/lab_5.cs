using System;
using System.Linq;
using System.Collections.Generic;

class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class lab_5
{
    public void Main()
    {
        List<Employee> employees = new List<Employee>
        {
            new Employee { Name = "Alice", Age = 25 },
            new Employee { Name = "Anish", Age = 30 },
            new Employee { Name = "Manoj", Age = 18 }
        };

        // Select only names using LINQ
        var names = employees.Select(e => e.Name).ToList();

        Console.WriteLine("Employee names: " + string.Join(", ", names));
    }
}