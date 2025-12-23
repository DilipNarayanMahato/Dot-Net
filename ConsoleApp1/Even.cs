using System;

public class Even
{
    public void Main()
    {
        for (int i = 100; i >= 1; i--)
        {
            if (i % 2 == 0)
            {
                Console.Write(i+" ");
            }
        }
    }
}
