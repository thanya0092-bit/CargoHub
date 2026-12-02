namespace CargoHub.Api.Data;

public static class SeedLogger
{
    private static readonly string LogBestand =
        Path.Combine(Directory.GetCurrentDirectory(), "Logs", "seed.log");

    public static void Log(string bericht)
    {
        // "/CargoHub.Api/Logs" 
        string map = Path.GetDirectoryName(LogBestand);

        Directory.CreateDirectory(map!); // map aanmaken als het niet bestaat

        string regel = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {bericht}";
        File.AppendAllText(LogBestand, regel + Environment.NewLine); // voegt bericht toe naar seed.log
        Console.WriteLine(regel);
    }
}