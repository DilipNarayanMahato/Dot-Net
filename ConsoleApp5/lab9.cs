using System;

class InvalidAgeException : Exception
{
    public InvalidAgeException(string msg) : base(msg) { }
}

class lab9
{
    public void Main()
    {
        Console.Write("Enter age: ");
        int age = int.Parse(Console.ReadLine());
        try
        {
            if (age < 20)
                throw new InvalidAgeException("Age must be at least 20.");
            Console.WriteLine("Age is valid.");
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
