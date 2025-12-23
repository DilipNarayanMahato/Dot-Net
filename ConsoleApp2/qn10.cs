using System;

class display
{
    public void Main()
    {
        Console.WriteLine("Enter your full name:");
        string name = Console.ReadLine();

        Console.WriteLine("Enter your age:");
        int age = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter your address:");
        string address = Console.ReadLine();

        Console.WriteLine("\nDisplaying Information:");
        Console.WriteLine($"Name : {name}");
        Console.WriteLine($"Age : {age}");
        Console.WriteLine($"Address : {address}");
    }
}