namespace CalendarWasm.Models;

public class CalendarEvent
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool AllDay { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public Guid CategoryId { get; set; }
    public List<Guid> AttendeeIds { get; set; } = new();
    public string? Location { get; set; }
    public string ColorHex { get; set; } = "#000000";
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
}
