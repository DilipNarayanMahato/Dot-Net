using System;

// Define delegate
delegate int Operation(int a, int b);

class lab_13
{
    public int Add(int x, int y)
    {
        return x + y;
    }

    public int Multiply(int x, int y)
    {
        return x * y;
    }

    public void Main()
    {
        Operation op;

        op = Add;
        Console.WriteLine("Addition: " + op(5, 3)); // Output: 8

        op = Multiply;
        Console.WriteLine("Multiplication: " + op(5, 3)); // Output: 15
    }
}
