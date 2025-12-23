using System;
using System.Linq;
using System.Collections.Generic;

class lab_2
{
    public void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        // Filter even numbers using LINQ and lambda
        var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

        Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));
    }
}