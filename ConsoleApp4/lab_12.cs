using System;
class Shape1
{
    public virtual void Draw() => Console.WriteLine("Drawing Shape");
}

class Circle2 : Shape1
{
    public override void Draw() => Console.WriteLine("Drawing Circle");
}

class Rectangle2 : Shape1
{
    public override void Draw() => Console.WriteLine("Drawing Rectangle");
}

class Triangle2 : Shape1
{
    public override void Draw() => Console.WriteLine("Drawing Triangle");
}

class lab_12
{
    public void Main()
    {
        Shape1 s;

        s = new Circle2(); s.Draw();
        s = new Rectangle2(); s.Draw();
        s = new Triangle2(); s.Draw();
    }
}
