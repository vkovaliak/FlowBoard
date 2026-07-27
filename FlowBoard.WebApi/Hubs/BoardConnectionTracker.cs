using System.Collections.Concurrent;

namespace FlowBoard.WebApi.Hubs;

public class BoardConnectionTracker
{
    private readonly ConcurrentDictionary<string, (Guid BoardId, Guid UserId)>
        _connections = new();

    public void Add(string connectionId, Guid boardId, Guid userId)
    {
        _connections[connectionId] = (boardId, userId);
    }

    public bool TryRemove(
        string connectionId, out Guid boardId, out Guid userId)
    {
        if (_connections.TryRemove(connectionId, out var info))
        {
            boardId = info.BoardId;
            userId = info.UserId;
            return true;
        }

        boardId = Guid.Empty;
        userId = Guid.Empty;
        return false;
    }

    public bool HasOtherConnections(
        string excludeConnectionId, Guid boardId, Guid userId)
    {
        return _connections.Any(kvp =>
            kvp.Key != excludeConnectionId
            && kvp.Value.BoardId == boardId
            && kvp.Value.UserId == userId);
    }

    public IReadOnlyCollection<Guid> GetOnlineUsers(Guid boardId)
    {
        return _connections.Values
            .Where(v => v.BoardId == boardId)
            .Select(v => v.UserId)
            .Distinct()
            .ToList();
    }
}