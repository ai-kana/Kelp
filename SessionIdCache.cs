public class SessionIdCache
{
    private readonly string _Path;
    private readonly List<string> _SessionIds;
    public static SessionIdCache Create(string path)
    {
        if (!File.Exists(path))
        {
            return new(new(), path);
        }

        using BinaryReader reader = new(File.OpenRead(path));
        int count = reader.ReadInt32();
        List<string> sessionIds = new(count);
        for (int i = 0; i < count; i++)
        {
            sessionIds.Add(reader.ReadString());
        }

        return new(sessionIds, path);
    }

    private SessionIdCache(List<string> sessionIds, string path)
    {
        _Path = path;
        _SessionIds = sessionIds;
    }

    public void Add(string sessionId)
    {
        _SessionIds.Add(sessionId);
    }

    public void Save()
    {
        using BinaryWriter writer = new(File.Open(_Path, FileMode.Create, FileAccess.Write));
        writer.Write(_SessionIds.Count);
        foreach (string sessionId in _SessionIds)
        {
            writer.Write(sessionId);
        }
    }

    public void Clear()
    {
        _SessionIds.Clear();
    }

    public IEnumerable<string> GetEnumerator()
    {
        return _SessionIds.AsEnumerable();
    }
}
