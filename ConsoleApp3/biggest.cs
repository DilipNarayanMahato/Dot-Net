using System;

class biggest
{
    public void Main()
    {
        Console.WriteLine("Enter three integers (comma separated):");
        int[] nums = Array.ConvertAll(Console.ReadLine().Split(','), int.Parse);

        int biggest = nums[0];

        if (nums[1] > biggest)
        {
            biggest = nums[1];
        }

        if (nums[2] > biggest)
        {
            biggest = nums[2];
        }

        Console.WriteLine($"Biggest number: {biggest}");
    }
}