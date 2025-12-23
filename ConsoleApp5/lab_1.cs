using System;

class lab_1
{
    public void Main()
    {
        // Define a lambda expression to square a number
        Func<int, int> square = x => x * x;

        // Test the lambda
        int number = 5;
        int result = square(number);
        Console.WriteLine($"Square of {number} is {result}");
    }
}