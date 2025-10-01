using CalendarWasm.Models;

namespace CalendarWasm.Services;

public class CalendarService(IndexedDbService dbService, DateTimeService dateTimeService)
{
    private readonly IndexedDbService _dbService = dbService;
    private readonly DateTimeService _dateTimeService = dateTimeService;

    private List<CalendarEvent>? _eventsCache;
    private List<Category>? _categoriesCache;
    private List<Attendee>? _attendeesCache;

    public async Task SeedInitialDataAsync()
    {
        var categories = await _dbService.GetAllAsync<Category>("categories");
        if (categories == null || categories.Length == 0)
        {
            var work = new Category { Id = Guid.NewGuid(), Name = "Work", ColorHex = "#2052B4", IsActive = true };
            var personal = new Category { Id = Guid.NewGuid(), Name = "Personal", ColorHex = "#28a745", IsActive = true };
            var travel = new Category { Id = Guid.NewGuid(), Name = "Travel", ColorHex = "#d63384", IsActive = true };

            await _dbService.AddAsync("categories", work);
            await _dbService.AddAsync("categories", personal);
            await _dbService.AddAsync("categories", travel);

            var attendees = new List<Attendee>
            {
                new() { Id = Guid.NewGuid(), Name = "Alice" },
                new() { Id = Guid.NewGuid(), Name = "Bob" },
                new() { Id = Guid.NewGuid(), Name = "Charlie" },
                new() { Id = Guid.NewGuid(), Name = "Dave" },
                new() { Id = Guid.NewGuid(), Name = "Eve" }
            };

            foreach (var attendee in attendees)
            {
                await _dbService.AddAsync("attendees", attendee);
            }

            var today = DateTime.UtcNow;
            var events = new List<CalendarEvent>
            {
                new() { Id = Guid.NewGuid(), Title = "Team Meeting", CategoryId = work.Id, StartUtc = new DateTime(today.Year, today.Month, today.Day, 10, 0, 0, DateTimeKind.Utc), EndUtc = new DateTime(today.Year, today.Month, today.Day, 11, 0, 0, DateTimeKind.Utc), AttendeeIds = new List<Guid> { attendees[0].Id, attendees[1].Id } },
                new() { Id = Guid.NewGuid(), Title = "Dentist Appointment", CategoryId = personal.Id, StartUtc = new DateTime(today.Year, today.Month, 15, 14, 0, 0, DateTimeKind.Utc), EndUtc = new DateTime(today.Year, today.Month, 15, 15, 0, 0, DateTimeKind.Utc) },
                new() { Id = Guid.NewGuid(), Title = "Trip to Hawaii", CategoryId = travel.Id, AllDay = true, StartUtc = _dateTimeService.NormalizeAllDayStart(new DateTime(today.Year, today.Month, 20)), EndUtc = _dateTimeService.NormalizeAllDayEnd(new DateTime(today.Year, today.Month, 25)) },
            };

            foreach (var ev in events)
            {
                await _dbService.AddAsync("events", ev);
            }
        }
    }

    public async Task<List<CalendarEvent>> GetEventsAsync(DateTime start, DateTime end)
    {
        if (_eventsCache == null)
        {
            var events = await _dbService.GetAllAsync<CalendarEvent>("events");
            _eventsCache = events?.ToList() ?? new();
        }
        return _eventsCache.Where(e => e.StartUtc < end && e.EndUtc > start).ToList();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        if (_categoriesCache == null)
        {
            var categories = await _dbService.GetAllAsync<Category>("categories");
            _categoriesCache = categories?.ToList() ?? new();
        }
        return _categoriesCache;
    }

    public async Task<List<Attendee>> GetAttendeesAsync()
    {
        if (_attendeesCache == null)
        {
            var attendees = await _dbService.GetAllAsync<Attendee>("attendees");
            _attendeesCache = attendees?.ToList() ?? new();
        }
        return _attendeesCache;
    }
    
    public async Task SaveEventAsync(CalendarEvent calendarEvent)
    {
        if (calendarEvent.Id == Guid.Empty)
        {
            calendarEvent.Id = Guid.NewGuid();
            calendarEvent.CreatedUtc = DateTime.UtcNow;
            await _dbService.AddAsync("events", calendarEvent);
        }
        else
        {
            calendarEvent.UpdatedUtc = DateTime.UtcNow;
            await _dbService.PutAsync("events", calendarEvent);
        }
        _eventsCache = null; // Invalidate cache
    }
    
     public async Task DeleteEventAsync(Guid id)
    {
        await _dbService.DeleteAsync("events", id);
        _eventsCache = null; // Invalidate cache
    }
}
