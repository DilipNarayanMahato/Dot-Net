using System;

// ===== STEP 1: Define and apply the attribute =====
[AttributeUsage(AttributeTargets.Class)]
public class DeveloperAttribute : Attribute
{
    public string Name { get; }
    public DeveloperAttribute(string name) => Name = name;
}

[Developer("Sita")] // Applying the attribute
class Product
{
    public string Name = "Mobile";
}

// ===== STEP 2: Read the attribute using reflection =====
class lab_6_1
{
    public void Main()
    {
        // Get the attribute from the Product class
        var attrs = typeof(Product).GetCustomAttributes(typeof(DeveloperAttribute), false);

        foreach (DeveloperAttribute attr in attrs)
        {
            Console.WriteLine("Developer: " + attr.Name); // Output: "Developer: Sita"
        }
    }
}