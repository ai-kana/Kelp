using Newtonsoft.Json;

public class Configuration
{
    [JsonProperty]
    public readonly string RuneLitePath = null!;
    [JsonProperty]
    public readonly string JavaPath = null!;
    [JsonIgnore]
    public string RuneLiteJar => Path.Combine(RuneLitePath, "RuneLite.jar");
}
