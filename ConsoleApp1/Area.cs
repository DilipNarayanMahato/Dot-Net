using System;

public class Area
{
    public void Main()
    {
        Console.Write("Enter length: ");
        double length = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter breadth: ");
        double breadth = Convert.ToDouble(Console.ReadLine());

        double area = length * breadth;
        Console.WriteLine($"Area of rectangle: {area}");
    }
}
