using CapCanvo.Core.Entities;

namespace CapCanvo.Core.Interfaces;

public interface IBoardRepository
{
    Task<Board?> GetByIdAsync(string boardId);
    Task<Board> CreateAsync(Board board);
    //Task<List<Board>> GetByUserIdAsync(string userId);
    //Task DeleteAsync(string boardId);
    Task<List<Board>> GetByOwnerIdAsync(string ownerId);
    // Scene-graph granular operations
    Task AddElementAsync(string boardId, BoardElement element);
    Task UpdateElementAsync(string boardId, string elementId, BoardElement updatedElement);
    Task DeleteElementAsync(string boardId, string elementId);
    Task<List<BoardElement>> GetElementsAsync(string boardId);
    Task UpdateShareTokenAsync(string boardId, string newToken);
}