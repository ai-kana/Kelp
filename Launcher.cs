using System.Diagnostics;

public static class Launcher
{
    public static void LaunchRunelite(
        string sessionId, 
        string characterId, 
        string displayName,
        Configuration configuration,
        string? profile = null)
    {
        string jarPath = configuration.RunelitePath;

        ProcessStartInfo start = new();
        start.Environment.Add("JX_SESSION_ID", sessionId);
        start.Environment.Add("JX_CHARACTER_ID", characterId);
        start.Environment.Add("JX_DISPLAY_NAME", displayName);
        start.FileName = configuration.JavaPath;
        
        string arguments;
        if (profile == null)
        {
            arguments = $"-jar {jarPath}";
        }
        else
        {
            arguments = $"-jar {jarPath} --profile={profile}";
        }
        start.Arguments = arguments;

        Process.Start(start);
    }
}

