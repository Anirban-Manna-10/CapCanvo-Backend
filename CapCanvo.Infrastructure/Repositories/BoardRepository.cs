using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;
using CapCanvo.Core.Interfaces;
using CapCanvo.Infrastructure.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CapCanvo.Infrastructure.Repositories;
public class BoardRepository(MongoDbContext context) : IBoardRepository
{
    private readonly MongoDbContext _context = context;

    public async Task<Board> CreateAsync(Board board)
    {
        await _context.Boards.InsertOneAsync(board);
        return board;
    }

    public async Task<Board?> GetByIdAsync(string id)
    {
        return await _context.Boards.Find(b => b.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Board?> GetByShareTokenAsync(string shareToken)
    {
        return await _context.Boards.Find(b => b.ShareToken == shareToken).FirstOrDefaultAsync();
    }

    public async Task<List<Board>> GetByOwnerIdAsync(string ownerId)
    {
        return await _context.Boards
            .Find(b => b.OwnerId == ownerId)
            .SortByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Board>> GetPublicBoardsAsync()
    {
        return await _context.Boards
            .Find(b => b.Type == BoardType.Public)
            .SortByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    // --- Scene-graph granular operations ---

    public async Task AddElementAsync(string boardId, BoardElement element)
    {
        var filter = Builders<Board>.Filter.Eq(b => b.Id, boardId);
        var update = Builders<Board>.Update
            .Push(b => b.Elements, element)
            .Set(b => b.UpdatedAt, DateTime.UtcNow);

        await _context.Boards.UpdateOneAsync(filter, update);
    }

    public async Task UpdateElementAsync(string boardId, string elementId, BoardElement updatedElement)
    {
        // Target the specific array element using the positional filtered operator ($[elem])
        var filter = Builders<Board>.Filter.Eq(b => b.Id, boardId);

        var arrayFilters = new List<ArrayFilterDefinition>
        {
            new BsonDocumentArrayFilterDefinition<BsonDocument>(
                new BsonDocument("elem._id", elementId))
        };

        var update = Builders<Board>.Update
            .Set("Elements.$[elem]", updatedElement)
            .Set(b => b.UpdatedAt, DateTime.UtcNow);

        await _context.Boards.UpdateOneAsync(filter, update,
            new UpdateOptions { ArrayFilters = arrayFilters });
    }

    public async Task DeleteElementAsync(string boardId, string elementId)
    {
        var filter = Builders<Board>.Filter.Eq(b => b.Id, boardId);
        var update = Builders<Board>.Update
            .PullFilter(b => b.Elements, e => e.Id == elementId)
            .Set(b => b.UpdatedAt, DateTime.UtcNow);

        await _context.Boards.UpdateOneAsync(filter, update);
    }

    public async Task<List<BoardElement>> GetElementsAsync(string boardId)
    {
        var board = await _context.Boards.Find(b => b.Id == boardId)
            .Project(b => b.Elements)
            .FirstOrDefaultAsync();

        return board ?? new List<BoardElement>();
    }

    public async Task UpdateShareTokenAsync(string boardId, string newToken)
    {
        var filter = Builders<Board>.Filter.Eq(b => b.Id, boardId);
        var update = Builders<Board>.Update
            .Set(b => b.ShareToken, newToken)
            .Set(b => b.UpdatedAt, DateTime.UtcNow);
        await _context.Boards.UpdateOneAsync(filter, update);
    }

    public async Task UpdateTypeAsync(string boardId, BoardType type)
    {
        var filter = Builders<Board>.Filter.Eq(b => b.Id, boardId);
        var update = Builders<Board>.Update
            .Set(b => b.Type, type)
            .Set(b => b.UpdatedAt, DateTime.UtcNow);
        await _context.Boards.UpdateOneAsync(filter, update);
    }
}