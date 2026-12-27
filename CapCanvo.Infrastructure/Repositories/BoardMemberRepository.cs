// CapCanvo.Infrastructure/Repositories/BoardMemberRepository.cs
using MongoDB.Driver;
using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;
using CapCanvo.Core.Interfaces;
using CapCanvo.Infrastructure.Persistence;

namespace CapCanvo.Infrastructure.Repositories
{
    public class BoardMemberRepository : IBoardMemberRepository
    {
        private readonly MongoDbContext _context;

        public BoardMemberRepository(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<BoardMember> CreateAsync(BoardMember member)
        {
            await _context.BoardMembers.InsertOneAsync(member);
            return member;
        }

        public async Task<List<BoardMember>> GetByUserIdAsync(string userId)
        {
            return await _context.BoardMembers.Find(m => m.UserId == userId).ToListAsync();
        }

        public async Task<List<BoardMember>> GetByBoardIdAsync(string boardId)
        {
            return await _context.BoardMembers.Find(m => m.BoardId == boardId).ToListAsync();
        }

        public async Task<BoardMember?> GetByBoardAndUserAsync(string boardId, string userId)
        {
            return await _context.BoardMembers
                .Find(m => m.BoardId == boardId && m.UserId == userId)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateRoleAsync(string boardId, string userId, BoardRole role)
        {
            var filter = Builders<BoardMember>.Filter.Where(m => m.BoardId == boardId && m.UserId == userId);
            var update = Builders<BoardMember>.Update.Set(m => m.Role, role);
            await _context.BoardMembers.UpdateOneAsync(filter, update);
        }

        public async Task DeleteAsync(string boardId, string userId)
        {
            await _context.BoardMembers.DeleteOneAsync(m => m.BoardId == boardId && m.UserId == userId);
        }
    }
}