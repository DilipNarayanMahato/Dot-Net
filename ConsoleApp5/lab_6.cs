using System;
using System.Linq;
using System.Collections.Generic;

class lab_6
{
   public void Main()
    {
        List<int> numbers = new List<int> { 5, 2, 8, 1, 9 };

        // Sort in descending order using LINQ
        var sorted = numbers.OrderByDescending(n => n).ToList();

        Console.WriteLine("Sorted numbers (descending): " + string.Join(", ", sorted));
    }
}