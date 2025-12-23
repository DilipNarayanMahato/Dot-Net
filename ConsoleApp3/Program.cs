//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter first array (comma separated):");
        int[] arr1 = Array.ConvertAll(Console.ReadLine().Split(','), int.Parse);

        Console.WriteLine("Enter second array (comma separated):");
        int[] arr2 = Array.ConvertAll(Console.ReadLine().Split(','), int.Parse);

        bool equal = true;

        if (arr1.Length != arr2.Length)
        {
            equal = false;
        }
        else
        {
            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] != arr2[i])
                {
                    equal = false;
                    break;
                }
            }
        }

        Console.WriteLine($"Arrays are equal: {equal}");

        //transpose obj = new transpose();
        //obj.Matrix();

        //jagged obj = new jagged();
        //obj.Main();

        //fibonacci obj = new fibonacci();
        //obj.Main();

        //sum obj = new sum();
        //obj.Main();

        //biggest obj = new biggest();
        //obj.Main();

        //quadratic obj = new quadratic();
        //obj.Main();
    }
}
