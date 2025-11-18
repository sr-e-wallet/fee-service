using FeeService.Domain.Common;
using FeeService.Domain.Enums;

namespace FeeService.Domain.ValueObjects;

public class FeeCalculationLogic : ValueObject
{
    public FeeRuleType Type { get; private set; }
    
    // For Fixed Fee
    public decimal? FixedAmount { get; private set; }
    
    // For Percentage Fee
    public decimal? PercentageRate { get; private set; }
    public decimal? MinFee { get; private set; }
    public decimal? MaxFee { get; private set; }
    
    // For Tiered Fee
    public List<FeeTier>? Tiers { get; private set; }

    private FeeCalculationLogic() { }

    public static FeeCalculationLogic CreateFixed(decimal amount)
    {
        return new FeeCalculationLogic
        {
            Type = FeeRuleType.Fixed,
            FixedAmount = amount
        };
    }

    public static FeeCalculationLogic CreatePercentage(
        decimal rate, 
        decimal? minFee = null, 
        decimal? maxFee = null)
    {
        if (rate < 0 || rate > 1)
            throw new ArgumentException("Percentage rate must be between 0 and 1");

        return new FeeCalculationLogic
        {
            Type = FeeRuleType.Percentage,
            PercentageRate = rate,
            MinFee = minFee,
            MaxFee = maxFee
        };
    }

    public static FeeCalculationLogic CreateTiered(List<FeeTier> tiers)
    {
        if (tiers == null || !tiers.Any())
            throw new ArgumentException("Tiers cannot be null or empty");

        return new FeeCalculationLogic
        {
            Type = FeeRuleType.Tiered,
            Tiers = tiers
        };
    }

    public static FeeCalculationLogic CreateMixed(
        decimal fixedAmount, 
        decimal percentageRate,
        decimal? minFee = null,
        decimal? maxFee = null)
    {
        return new FeeCalculationLogic
        {
            Type = FeeRuleType.Mixed,
            FixedAmount = fixedAmount,
            PercentageRate = percentageRate,
            MinFee = minFee,
            MaxFee = maxFee
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return FixedAmount;
        yield return PercentageRate;
        yield return MinFee;
        yield return MaxFee;
        
        if (Tiers != null)
            foreach (var tier in Tiers)
                yield return tier;
    }
}
