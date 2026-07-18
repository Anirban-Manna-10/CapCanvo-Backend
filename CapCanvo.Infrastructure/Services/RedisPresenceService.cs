using StackExchange.Redis;
using CapCanvo.Core.Interfaces;

namespace CapCanvo.Infrastructure.Services;

public class RedisPresenceService(IConnectionMultiplexer redis) : IPresenceService
{
    private readonly IDatabase _db = redis.GetDatabase();

    private static string Key(string boardId) => $"presence:board:{boardId}";

    public async Task AddUserToBoard(string boardId, string connectionId)
    {
        await _db.SetAddAsync(Key(boardId), connectionId);
        // remove user after expire time from board
        await _db.KeyExpireAsync(Key(boardId), TimeSpan.FromHours(6));
    }

    public async Task RemoveUserFromBoard(string boardId, string connectionId)
    {
        await _db.SetRemoveAsync(Key(boardId), connectionId);
    }

    public async Task<List<string>> GetActiveUsersOnBoard(string boardId)
    {
        var members = await _db.SetMembersAsync(Key(boardId));
        return members.Select(m => m.ToString()).ToList();
    }
}