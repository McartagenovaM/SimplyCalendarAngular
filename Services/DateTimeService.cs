namespace CalendarWasm.Services;

public class DateTimeService
{
    public DateTime ToLocal(DateTime utc) => utc.ToLocalTime();
    public DateTime ToUtc(DateTime local) => local.ToUniversalTime();

    public (DateTime, DateTime) GetMonthRange(DateTime date)
    {
        var start = new DateTime(date.Year, date.Month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        return (start, end);
    }

    public (DateTime, DateTime) GetWeekRange(DateTime date)
    {
        var start = date.AddDays(-(int)date.DayOfWeek);
        var end = start.AddDays(6);
        return (start, end);
    }

    public (DateTime, DateTime) GetDayRange(DateTime date)
    {
        return (date.Date, date.Date.AddDays(1).AddTicks(-1));
    }

    public DateTime NormalizeAllDayStart(DateTime date) => date.Date;
    public DateTime NormalizeAllDayEnd(DateTime date) => date.Date.AddDays(1).AddTicks(-1);
}
