using System;

class fibonacci
{
    public int Fibonacci(int n)
    {
        if (n <= 1)
            return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    public void Main()
    {
        Console.WriteLine("Enter n for Fibonacci number:");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"Fibonacci({n}) = {Fibonacci(n)}");
    }
}