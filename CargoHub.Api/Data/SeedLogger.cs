namespace CargoHub.Api.Data;

public static class SeedLogger
{
    private static readonly string LogFile =
        Path.Combine(Directory.GetCurrentDirectory(), "Logs", "seed.log");

    public static void Log(string message)
    {
        // "/CargoHub.Api/Logs" 
        string folder = Path.GetDirectoryName(LogFile);

        Directory.CreateDirectory(folder!); // create the folder if it does not exist

        string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        File.AppendAllText(LogFile, line + Environment.NewLine); // add the message to seed.log
        Console.WriteLine(line);
    }
}