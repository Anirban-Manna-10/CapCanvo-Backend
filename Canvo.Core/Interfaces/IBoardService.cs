using CapCanvo.Core.DTOs;
using CapCanvo.Core.Entities;

namespace CapCanvo.Core.Interfaces
{
    public interface IBoardService
    {
        Task<BoardResponse> CreateBoardAsync(string ownerId, string ownerName, CreateBoardRequest request);
        Task<List<BoardResponse>> GetMyBoardsAsync(string userId);
        Task<BoardResponse> GetBoard(string id, string userId);
        Task<string> RegenerateShareCodeAsync(string boardId, string userId);
    }
}
