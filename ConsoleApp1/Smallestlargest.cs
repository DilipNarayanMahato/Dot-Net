using System;

public class Smallestlargst
{
    public void Main()
    {
        Console.Write("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int smallest = (num1 < num2) ? num1 : num2;
        int largest = (num1 > num2) ? num1 : num2;

        Console.WriteLine($"Smallest: {smallest}");
        Console.WriteLine($"Largest: {largest}");
    }
}
