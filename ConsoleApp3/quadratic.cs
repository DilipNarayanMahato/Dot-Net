using System;

class quadratic
{
    public void Main()
    {
        Console.WriteLine("Enter coefficients a, b, c (comma separated):");
        double[] coeffs = Array.ConvertAll(Console.ReadLine().Split(','), double.Parse);

        double a = coeffs[0], b = coeffs[1], c = coeffs[2];
        double discriminant = b * b - 4 * a * c;

        if (discriminant > 0)
        {
            double root1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
            double root2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
            Console.WriteLine($"Two real roots: {root1} and {root2}");
        }
        else if (discriminant == 0)
        {
            double root = -b / (2 * a);
            Console.WriteLine($"One real root: {root}");
        }
        else
        {
            Console.WriteLine("No real roots exist.");
        }
    }
}