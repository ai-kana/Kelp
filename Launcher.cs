using System.Diagnostics;

public static class Launcher
{
    private static string GetArguments(Configuration configuration, string? profile)
    {
        string ret = $" -jar {configuration.RuneLiteJar}";
        if (profile == null || profile == string.Empty)
        {
            return ret;
        }

        ret += $" --profile=\"{profile}\"";
        return ret;
    }

    private static void ConfigureForProxyChains(ProcessStartInfo info, Configuration configuration, string proxyChainsConfig)
    {
        info.FileName = "proxychains";
        info.Arguments = $"-f {proxyChainsConfig} {configuration.JavaPath}";
    }

    private static void ConfigureForNormal(ProcessStartInfo info, Configuration configuration)
    {
        info.FileName = configuration.JavaPath;
    }

    public static void LaunchRunelite(
        string sessionId, 
        string characterId, 
        string displayName,
        Configuration configuration,
        string? proxyChainsConfig = null,
        string? profile = null)
    {
        string jarPath = configuration.RuneLiteJar;

        ProcessStartInfo start = new();
        start.Environment.Add("JX_SESSION_ID", sessionId);
        start.Environment.Add("JX_CHARACTER_ID", characterId);
        start.Environment.Add("JX_DISPLAY_NAME", displayName);
        string arguments = GetArguments(configuration, profile);
        start.CreateNoWindow = true;

        if (proxyChainsConfig == null || proxyChainsConfig == string.Empty)
        {
            ConfigureForNormal(start, configuration);
        }
        else
        {
            ConfigureForProxyChains(start, configuration, proxyChainsConfig);
        }
        start.Arguments += arguments;
        start.RedirectStandardOutput = true;

        Console.WriteLine($"Launching runelite \"{start.FileName} {start.Arguments}\"");

        Process.Start(start);
    }

    public static void LaunchRuneliteConfigure(Configuration configuration)
    {
        ProcessStartInfo start = new();
        start.FileName = configuration.JavaPath;
        start.Arguments = $"-jar {configuration.RuneLiteJar} --configure";
        Process.Start(start);
    }
}

