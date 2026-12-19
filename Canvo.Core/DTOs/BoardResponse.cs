using CapCanvo.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapCanvo.Core.DTOs
{
    public class BoardResponse
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string OwnerId { get; set; } = default!;
        public string OwnerName { get; set; } = default!;
        public string ShareToken { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<BoardElement> Elements { get; set; } = new();
    }
}
