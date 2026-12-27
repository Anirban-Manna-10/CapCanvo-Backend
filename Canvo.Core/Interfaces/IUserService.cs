using CapCanvo.Core.DTOs;
using CapCanvo.Core.Entities;
using System.Security.Claims;

namespace CapCanvo.Core.Interfaces
{
    public interface IUserService
    {
        Task<User> GetAsync(string id);
        Task<UserResponse> SyncUserAsync(string clerkId, SyncUserRequest request);
        Task<User> GetByClerkIdAsync(string clerkId);
        Task<User?> GetByEmailAsync(string email);
        Task<List<User>> GetByIdsAsync(IEnumerable<string> ids);
        Task<User> GetCurrentUser(ClaimsPrincipal user);
    }
}
