using System;

class demons
{
    // const must be initialized at declaration and is compile-time constant
    const double PI = 3.14159;
    
    // readonly can be initialized at declaration or in constructor
    readonly int MaxValue;
    
    public demons()
    {
        MaxValue = 100; // Can be set in constructor
    }
    
    public void Main()
    {
        demons demo = new demons();
        
        Console.WriteLine($"PI (const): {PI}");
        Console.WriteLine($"MaxValue (readonly): {demo.MaxValue}");
        
        // PI = 3.14; // Error - const cannot be changed
        // demo.MaxValue = 200; // Error - readonly can only be set in constructor
    }
}