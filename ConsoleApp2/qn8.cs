using System;

class boolean
{
    public void Main()
    {
        Console.WriteLine("Enter two boolean values (true/false):");
        bool a = bool.Parse(Console.ReadLine());
        bool b = bool.Parse(Console.ReadLine());

        Console.WriteLine($"a & b: {a & b}");  // Always evaluates both
        Console.WriteLine($"a && b: {a && b}"); // Short-circuits if first is false
        Console.WriteLine($"a | b: {a | b}");   // Always evaluates both
        Console.WriteLine($"a || b: {a || b}"); // Short-circuits if first is true
        Console.WriteLine($"a ^ b: {a ^ b}");   // XOR - true if different
    }
}