using System;
using System.Threading.Tasks;

public class lab_6_2
{
    public async Task TaskMain()
    {
        Task t1 = DoTask("A", 2000);
        Task t2 = DoTask("B", 3000);
        Task t3 = DoTask("C", 1000);


        await Task.WhenAll(t1, t2, t3);

        Console.WriteLine("All tasks in lab_6_2 completed.");
    }

    private async Task DoTask(string name, int delay)
    {
        Console.WriteLine($"Task {name} started.");
        await Task.Delay(delay);
        Console.WriteLine($"Task {name} finished after {delay} ms.");
    }
}
