// CapCanvo.Core/Entities/Board.cs
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using CapCanvo.Core.Common;
using CapCanvo.Core.Enums;

namespace CapCanvo.Core.Entities
{
    public class Board : IdModel
    {
        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("ownerId")]
        public string OwnerId { get; set; } = string.Empty;

        [BsonElement("ownerName")]
        public string OwnerName { get; set; } = string.Empty;

        [BsonElement("shareToken")]
        public string ShareToken { get; set; } = Guid.NewGuid().ToString("N");

        [BsonElement("type")]
        [BsonRepresentation(BsonType.String)]
        public BoardType Type { get; set; } = BoardType.Private;
           
        public List<BoardElement> Elements { get; set; } = new();

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        [BsonIgnoreIfDefault, BsonIgnoreIfNull]
        public List<BoardMember> BoardMember { get; set; } = new();
    }
}