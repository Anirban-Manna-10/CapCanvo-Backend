namespace CapCanvo.Core.Interfaces;

public interface IPresenceService
{
    Task AddUserToBoard(string boardId, string connectionId);
    Task RemoveUserFromBoard(string boardId, string connectionId);
    Task<List<string>> GetActiveUsersOnBoard(string boardId);
}