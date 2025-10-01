namespace CalendarWasm.Models;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#000000";
    public bool IsActive { get; set; }
}
