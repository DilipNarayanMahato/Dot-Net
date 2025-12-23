using System;

// Event data class
class DownloadEventArgs : EventArgs
{
    public string FileName { get; }

    public DownloadEventArgs(string fileName)
    {
        FileName = fileName;
    }
}

// Publisher class
class DownloadManager
{
    public event EventHandler<DownloadEventArgs> DownloadCompleted;

    public void StartDownload(string fileName)
    {
        Console.WriteLine("Downloading " + fileName + "...");
        System.Threading.Thread.Sleep(1000); // Simulate time delay
        OnDownloadCompleted(fileName);
    }

    protected virtual void OnDownloadCompleted(string fileName)
    {
        DownloadCompleted?.Invoke(this, new DownloadEventArgs(fileName));
    }
}

// Subscriber (main)
class lab_15
{
    public void Main()
    {
        DownloadManager dm = new DownloadManager();

        dm.DownloadCompleted += (sender, e) =>
        {
            Console.WriteLine("Download finished: " + e.FileName);
        };

        dm.StartDownload("myfile.zip");
    }
}
