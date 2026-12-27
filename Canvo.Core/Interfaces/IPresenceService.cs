using CapCanvo.Core.DTOs;

namespace CapCanvo.Core.Interfaces;

public interface IPresenceService
{
    Task AddUserToBoard(string boardId, ActiveUserDto user);
    Task RemoveUserFromBoard(string boardId, string connectionId);
    Task<List<ActiveUserDto>> GetActiveUsersOnBoard(string boardId);
}