namespace CapCanvo.Core.Entities;
public enum ElementType
{
    Path,// PEN stroke
    Rectangle,
    Ellipse,
    Line,
    Text,
    StickyNote,
    Image
}

public class BoardElement
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public ElementType Type { get; set; }

    // Geometry — used differently depending on Type
    public double X { get; set; }
    public double Y { get; set; }
    public double? Width { get; set; }
    public double? Height { get; set; }
    public List<Point>? Points { get; set; }   // for Path/Line

    // Style
    public string StrokeColor { get; set; } = "#000000";
    public string? FillColor { get; set; }
    public double StrokeWidth { get; set; } = 2;

    // Content
    public string? Text { get; set; }
    public string? ImageUrl { get; set; }

    // Ordering & metadata
    public int ZIndex { get; set; }
    public string CreatedBy { get; set; } = default!;   // Clerk userId
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Point
{
    public double X { get; set; }
    public double Y { get; set; }
}

