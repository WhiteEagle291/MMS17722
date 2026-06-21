using MMS17722.Server.Models;


namespace MMS17722.Server.Storage;

public class ImageStorage
{
    private readonly Dictionary<string, ImageSession> _sessions = new();

    public void Add(ImageSession session)
    {
        _sessions[session.Id] = session;
    }

    public ImageSession? Get(string id)
    {
        return _sessions.TryGetValue(id, out var session)
            ? session
            : null;
    }

    public bool Remove(string id)
    {
        return _sessions.Remove(id);
    }
}