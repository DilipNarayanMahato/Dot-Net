using System;

class Enum
{
    enum WeekDays { Sun, Mon, Tue, Wed, Thu, Fri, Sat }

    public void Main()
    {
        WeekDays today = WeekDays.Wed;
        Console.WriteLine("Today is: " + today);
    }
}
