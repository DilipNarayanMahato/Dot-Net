using System;

class abcd
{
    public void Main()
    {
        Console.Write("Enter a four-digit number: ");
        int number = int.Parse(Console.ReadLine());

        int d = number % 10;
        int c = (number / 10) % 10;
        int b = (number / 100) % 10;
        int a = (number / 1000) % 10;

        // Sum of digits
        int sum = a + b + c + d;
        Console.WriteLine($"Sum of digits: {sum}");

        // Reversed number
        Console.WriteLine($"Reversed: {d}{c}{b}{a}");

        // Last digit first
        Console.WriteLine($"Last digit first: {d}{a}{b}{c}");

        // Swap second and third digits
        Console.WriteLine($"Swapped 2nd and 3rd: {a}{c}{b}{d}");
    }
}