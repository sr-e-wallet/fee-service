using FeeService.Domain.Common;

namespace FeeService.Domain.ValueObjects;

public class TimeRestriction : ValueObject
{
    public List<int>? DayOfWeek { get; private set; }
    public TimeSpan? StartTime { get; private set; }
    public TimeSpan? EndTime { get; private set; }

    private TimeRestriction() { }

    public TimeRestriction(
        List<int>? dayOfWeek = null,
        TimeSpan? startTime = null,
        TimeSpan? endTime = null)
    {
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }

    public bool IsSatisfiedBy(DateTime transactionTime)
    {
        // Check day of week (1 = Monday, 7 = Sunday)
        if (DayOfWeek != null && DayOfWeek.Any())
        {
            int dayNumber = transactionTime.DayOfWeek == System.DayOfWeek.Sunday 
                ? 7 
                : (int)transactionTime.DayOfWeek;
            
            if (!DayOfWeek.Contains(dayNumber))
                return false;
        }

        // Check time range
        var currentTime = transactionTime.TimeOfDay;
        
        if (StartTime.HasValue && currentTime < StartTime.Value)
            return false;

        if (EndTime.HasValue && currentTime > EndTime.Value)
            return false;

        return true;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        if (DayOfWeek != null)
            foreach (var day in DayOfWeek.OrderBy(d => d))
                yield return day;
        
        yield return StartTime;
        yield return EndTime;
    }
}
