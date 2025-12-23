using System;

     public class SI
    {
        public void Main()
        {
            Console.Write("Enter principal amount: ");
            double principal = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter time (in years): ");
            double time = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter rate of interest: ");
            double rate = Convert.ToDouble(Console.ReadLine());

            double simpleInterest = (principal * time * rate) / 100;
            Console.WriteLine($"Simple Interest: {simpleInterest}");
        }
    }
