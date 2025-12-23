using System;

public class Day
{
    public void Main()
    {
        Console.Write("Enter a number (1-7): ");
        int dayNumber = Convert.ToInt32(Console.ReadLine());

        string day;

        switch (dayNumber)
        {
            case 1: day = "Sunday"; break;
            case 2: day = "Monday"; break;
            case 3: day = "Tuesday"; break;
            case 4: day = "Wednesday"; break;
            case 5: day = "Thursday"; break;
            case 6: day = "Friday"; break;
            case 7: day = "Saturday"; break;
            default: day = "Invalid day number"; break;
        }

        Console.WriteLine($"Day of week: {day}");
    }
}
