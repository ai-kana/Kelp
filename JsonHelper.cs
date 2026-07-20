using Newtonsoft.Json;

public class JsonHelper
{
    public static async Task<T> ReadObjectAsync<T>(string path)
    {
        using StreamReader reader = new(File.Open(path, FileMode.Open, FileAccess.Read));
        string json = await reader.ReadToEndAsync();
        return JsonConvert.DeserializeObject<T>(json) ?? throw new();
    }
}
