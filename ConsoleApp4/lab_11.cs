using System;

// Generic class definition
class Box<T>
{
    private T value;

    public void SetValue(T val)
    {
        value = val;
    }

    public T GetValue()
    {
        return value;
    }
}

// Main program
class lab_11
{
   public void Main()
    {
        // Box for int
        Box<int> intBox = new Box<int>();
        intBox.SetValue(100);
        Console.WriteLine("Integer value: " + intBox.GetValue());

        // Box for string
        Box<string> strBox = new Box<string>();
        strBox.SetValue("Hello C#");
        Console.WriteLine("String value: " + strBox.GetValue());
    }
}
