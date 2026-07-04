using CapCanvo.Core.Common;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapCanvo.Core.Entities
{
    public class CanvasStroke : IdNameModel
    {
        public string BoardId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public List<float> Points { get; set; } = [];
        public string StrokeColor { get; set; } = "#000000";
        public float StrokeWidth { get; set; } = 3;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
