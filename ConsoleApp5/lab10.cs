using System;

class lab10
{
    public void Register(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new Exception("Username is required.");
        Console.WriteLine("Registered: " + username);
    }

    public void Log(Exception ex) => Console.WriteLine("Log: " + ex.Message);

    public void Main()
    {
        try { Register(""); }
        catch (Exception ex) { Log(ex); }
    }
}
