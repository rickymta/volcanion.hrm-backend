using VolcanionHRM.Domain.Common;

namespace VolcanionHRM.Domain.ValueObjects;

public class TimeRange : ValueObject
{
    public TimeSpan Start { get; private set; }
    public TimeSpan End { get; private set; }

    private TimeRange() { } // EF Core

    public TimeRange(TimeSpan start, TimeSpan end)
    {
        if (start >= end)
            throw new ArgumentException("Start time must be before end time");
        
        Start = start;
        End = end;
    }

    public TimeSpan Duration => End - Start;

    public bool Overlaps(TimeRange other)
    {
        return Start < other.End && End > other.Start;
    }

    public bool Contains(TimeSpan time)
    {
        return time >= Start && time <= End;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }

    public override string ToString()
    {
        return $"{Start:hh\\:mm} - {End:hh\\:mm}";
    }
}
