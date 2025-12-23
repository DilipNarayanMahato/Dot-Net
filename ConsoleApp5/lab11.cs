using System;
using System.Threading.Tasks;

class lab11
{
    public async Task DownloadDataAsync()
    {
        Console.WriteLine("Downloading data...");
        await Task.Delay(2000); // Simulate download
        Console.WriteLine("Download completed!");
    }

    public async Task Main()
    {
        Console.WriteLine("Starting program...");
        await DownloadDataAsync();
        Console.WriteLine("Program finished.");
    }
}