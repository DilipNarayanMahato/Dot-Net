using System;

class sequence
{
    public void Main()
    {
        double sum = 1.0;
        for (int i = 2; i <= 10; i++) // Enough iterations for precision
        {
            if (i % 2 == 0)
                sum += 1.0 / i;
            else
                sum -= 1.0 / i;
        }

        Console.WriteLine($"Sum with precision 0.001: {sum:F3}");
    }
}