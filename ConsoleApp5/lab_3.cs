using System;
using System.Collections.Generic;

class Lab_3
{
   public void Main()
    {
        List<string> names = new List<string> { "Dilip", "Manish", "Anjali", "Zoe" };

        // Sort in descending order using lambda
        names.Sort((a, b) => b.CompareTo(a));

        Console.WriteLine("Sorted names (descending): " + string.Join(", ", names));
    }
}