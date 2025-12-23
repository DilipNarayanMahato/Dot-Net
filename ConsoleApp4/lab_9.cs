using System;

// Abstract base class
abstract class Shape
{
    public abstract double GetArea();
}

// Circle implementation
class Circle : Shape
{
    public double Radius = 5;
    public override double GetArea() => Math.PI * Radius * Radius;
}

// Rectangle implementation
class Rectangle : Shape
{
    public double Width = 4, Height = 3;
    public override double GetArea() => Width * Height;
}

class lab_9
{
    public void Main()
    {
        // Create instances (using base class reference)
        Shape circle = new Circle();
        Shape rectangle = new Rectangle();

        // Calculate and display areas
        Console.WriteLine($"Circle Area: {circle.GetArea():F2}");
        Console.WriteLine($"Rectangle Area: {rectangle.GetArea():F2}");

  
    }
}