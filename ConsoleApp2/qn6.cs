using System;

class greater
{
    public void Main()
    {
        Console.WriteLine("Enter two numbers:");
        int num1 = int.Parse(Console.ReadLine());
        int num2 = int.Parse(Console.ReadLine());

        int greater = Math.Max(num1, num2);
        Console.WriteLine($"Greater number: {greater}");
    }
}