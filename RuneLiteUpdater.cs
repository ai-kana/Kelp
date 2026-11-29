using Newtonsoft.Json.Linq;

public static class RuneLiteUpdater
{
    private const string VersionPath = "version.dat";

    private static Version? GetLocalVersion(Configuration configuration)
    {
        BinaryReader reader;
        try
        {
            reader = new(File.Open(Path.Combine(configuration.RuneLitePath, VersionPath), FileMode.Open, FileAccess.Read));
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch
        {
            throw;
        }

        string version = reader.ReadString();
        reader.Dispose();

        return Version.Parse(version);
    }

    private static void SetLocalVersion(Configuration configuration, Version version)
    {
        using BinaryWriter writer = new(File.Open(Path.Combine(configuration.RuneLitePath, VersionPath), FileMode.Create, FileAccess.Write));
        writer.Write(version.ToString());
    }

    private static async Task DownloadRuneLite(Configuration configuration, string url)
    {
        using HttpClient client = new();
        client.DefaultRequestHeaders.Add("User-Agent", "KelpLauncher");
        using Stream stream = await client.GetStreamAsync(url);
        using FileStream file = File.Open(configuration.RuneLiteJar, FileMode.Create, FileAccess.Write);
        await stream.CopyToAsync(file);
    }

    private readonly struct RemoteData
    {
        public readonly Version Version;
        public readonly string DownloadURL;
        public RemoteData(Version version, string downloadUrl)
        {
            Version = version;
            DownloadURL = downloadUrl;
        }
    }

    private static async Task UpdateRuneLite(Configuration configuration, RemoteData data)
    {
        await DownloadRuneLite(configuration, data.DownloadURL);
        SetLocalVersion(configuration, data.Version);
    }

    private static async Task<RemoteData> GetRemoteData()
    {
        using HttpClient client = new();
        client.DefaultRequestHeaders.Add("User-Agent", "KelpLauncher");
        using HttpRequestMessage request = new(HttpMethod.Get, "https://api.github.com/repos/runelite/launcher/releases/latest");
        using HttpResponseMessage response = await client.SendAsync(request);

        JObject json = JObject.Parse(await response.Content.ReadAsStringAsync());
        string version = json["tag_name"]?.Value<string>() ?? throw new("Missing tag name");

        JToken token = json["assets"]?.First(x => x["name"]?.Value<string>() == "RuneLite.jar") ?? throw new("Missing RuneLite.jar");
        string download = token["browser_download_url"]?.Value<string>() ?? throw new("Failed to find download URL");

        return new(Version.Parse(version), download);
    }

    public static async Task Update(Configuration configuration)
    {
        Version? local = GetLocalVersion(configuration);
        RemoteData remote = await GetRemoteData();
        if (local == null)
        {
            await UpdateRuneLite(configuration, remote);
        }

        if (local < remote.Version)
        {
            await UpdateRuneLite(configuration, remote);
        }

        if (!File.Exists(configuration.RuneLiteJar))
        {
            await UpdateRuneLite(configuration, remote);
        }
    }
}
