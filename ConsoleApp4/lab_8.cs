using System;

class Student
{
    private int[] marks = new int[5];

    public int this[int i]
    {
        get => marks[i];
        set => marks[i] = value;
    }

    public void ShowAllMarks()
    {
        for (int i = 0; i < marks.Length; i++)
            Console.WriteLine($"Subject {i + 1}: {marks[i]}");
    }
}
