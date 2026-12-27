using System.Text.Json;
using CapCanvo.Core.DTOs;
using CapCanvo.Core.Interfaces;
using StackExchange.Redis;

namespace CapCanvo.Infrastructure.Services;

public class RedisPresenceService(IConnectionMultiplexer redis) : IPresenceService
{
    private readonly IDatabase _db = redis.GetDatabase();

    private static string Key(string boardId) => $"presence:v2:board:{boardId}";

    public async Task AddUserToBoard(string boardId, ActiveUserDto user)
    {
        var json = JsonSerializer.Serialize(user);
        await _db.HashSetAsync(Key(boardId), user.ConnectionId, json);
        await _db.KeyExpireAsync(Key(boardId), TimeSpan.FromHours(6));
    }

    public async Task RemoveUserFromBoard(string boardId, string connectionId)
    {
        await _db.HashDeleteAsync(Key(boardId), connectionId);
    }

    public async Task<List<ActiveUserDto>> GetActiveUsersOnBoard(string boardId)
    {
        var entries = await _db.HashValuesAsync(Key(boardId));
        var users = new List<ActiveUserDto>();

        foreach (var entry in entries)
        {
            if (entry.IsNullOrEmpty) continue;
            var user = JsonSerializer.Deserialize<ActiveUserDto>(entry.ToString());
            if (user is not null)
                users.Add(user);
        }

        // Deduplicate by UserId so multiple tabs for the same user appear once
        return users
            .GroupBy(u => string.IsNullOrEmpty(u.UserId) ? u.ConnectionId : u.UserId)
            .Select(g => g.First())
            .ToList();
    }
}