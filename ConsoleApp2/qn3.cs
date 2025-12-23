using System;

public class value
{
    public void Main()
    {
        // Value type example
        int a = 10;
        int b = a; // Creates a copy
        b = 20;
        Console.WriteLine($"Value types: a = {a}, b = {b}"); // a remains 10

        // Reference type example
        int[] arr1 = { 1, 2, 3 };
        int[] arr2 = arr1; // Both reference same array
        arr2[0] = 100;
        Console.WriteLine($"Reference types: arr1[0] = {arr1[0]}, arr2[0] = {arr2[0]}"); // Both show 100
    }
}