using System;
using System.IO;
using System.Threading.Tasks;

class lab_6_3
{
    public async Task Main()
    {
        string filePath = "data.txt";

        // Write to file
        await File.WriteAllTextAsync(filePath, "Hello Async File I/O");

        // Read from file
        string content = await File.ReadAllTextAsync(filePath);

        // Print content
        Console.WriteLine(content);
    }
}