using System;

class sum
{
    public void Main()
    {
        int[] numbers = { 10, 45, 67, 12, 15 };
        int sum = 0;

        foreach (int num in numbers)
        {
            sum += num;
        }

        Console.WriteLine($"Sum of elements: {sum}");
    }
}