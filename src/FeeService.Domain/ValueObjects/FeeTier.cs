using FeeService.Domain.Common;

namespace FeeService.Domain.ValueObjects;

public class FeeTier : ValueObject
{
    public decimal Min { get; private set; }
    public decimal? Max { get; private set; }
    public decimal Rate { get; private set; }

    private FeeTier() { }

    public FeeTier(decimal min, decimal? max, decimal rate)
    {
        if (rate < 0 || rate > 1)
            throw new ArgumentException("Rate must be between 0 and 1");

        if (max.HasValue && max.Value <= min)
            throw new ArgumentException("Max must be greater than Min");

        Min = min;
        Max = max;
        Rate = rate;
    }

    public bool IsInRange(decimal amount)
    {
        if (amount < Min)
            return false;

        if (Max.HasValue && amount > Max.Value)
            return false;

        return true;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Min;
        yield return Max;
        yield return Rate;
    }
}
