using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;

namespace CapCanvo.Core.Interfaces;

public interface IBoardRepository
{
    Task<Board?> GetByIdAsync(string boardId);
    Task<Board?> GetByShareTokenAsync(string shareToken);
    Task<Board> CreateAsync(Board board);
    Task<List<Board>> GetByOwnerIdAsync(string ownerId);
    Task<List<Board>> GetPublicBoardsAsync();
    // Scene-graph granular operations
    Task AddElementAsync(string boardId, BoardElement element);
    Task UpdateElementAsync(string boardId, string elementId, BoardElement updatedElement);
    Task DeleteElementAsync(string boardId, string elementId);
    Task<List<BoardElement>> GetElementsAsync(string boardId);
    Task UpdateShareTokenAsync(string boardId, string newToken);
    Task UpdateTypeAsync(string boardId, BoardType type);
}