using System;
using System.Linq;
using System.Collections.Generic;

class lab_4
{
    public void Main()
    {
        List<int> numbers = new List<int> { 10, 15, 20, 25, 30 };

        // LINQ query to get even numbers
        var evens = from num in numbers
                    where num % 2 == 0
                    select num;

        Console.WriteLine("Even numbers: " + string.Join(", ", evens));
    }
}