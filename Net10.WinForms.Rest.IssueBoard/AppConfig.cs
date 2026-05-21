namespace Net10.WinForms.Rest.IssueBoard;

internal static class AppConfig
{
    public const string ApiBaseUrl = "https://localhost:7263";
    private static readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IssueBoardWinForms",
        "settings.txt");

    public static string LoadAuthorName()
    {
        try
        {
            if (File.Exists(_settingsPath))
                return File.ReadAllText(_settingsPath).Trim();
        }
        catch { }
        return string.Empty;
    }

    public static void SaveAuthorName(string name)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            File.WriteAllText(_settingsPath, name);
        }
        catch { }
    }
}
