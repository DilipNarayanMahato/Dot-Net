using System;

interface IDrawable
{
    void Draw();
}

class Circle1 : IDrawable
{
    public void Draw() => Console.WriteLine("Drawing Circle");
}

class Square : IDrawable
{
    public void Draw() => Console.WriteLine("Drawing Square");
}

class lab_10
{
    public void Main()
    {
        IDrawable d1 = new Circle1();
        IDrawable d2 = new Square();

        d1.Draw();
        d2.Draw();
    }
}
