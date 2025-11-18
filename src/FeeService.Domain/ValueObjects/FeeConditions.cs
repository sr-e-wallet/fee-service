using FeeService.Domain.Common;

namespace FeeService.Domain.ValueObjects;

public class FeeConditions : ValueObject
{
    public decimal? MinAmount { get; private set; }
    public decimal? MaxAmount { get; private set; }
    public List<string>? AllowedChannels { get; private set; }
    public List<string>? AllowedUserTiers { get; private set; }
    public List<Guid>? SpecificMerchants { get; private set; }
    public TimeRestriction? TimeRestrictions { get; private set; }

    private FeeConditions() { }

    public FeeConditions(
        decimal? minAmount = null,
        decimal? maxAmount = null,
        List<string>? allowedChannels = null,
        List<string>? allowedUserTiers = null,
        List<Guid>? specificMerchants = null,
        TimeRestriction? timeRestrictions = null)
    {
        MinAmount = minAmount;
        MaxAmount = maxAmount;
        AllowedChannels = allowedChannels;
        AllowedUserTiers = allowedUserTiers;
        SpecificMerchants = specificMerchants;
        TimeRestrictions = timeRestrictions;
    }

    public bool IsSatisfiedBy(TransactionData data)
    {
        // Check amount range
        if (MinAmount.HasValue && data.Amount < MinAmount.Value)
            return false;

        if (MaxAmount.HasValue && data.Amount > MaxAmount.Value)
            return false;

        // Check allowed channels
        if (AllowedChannels != null && AllowedChannels.Any() && 
            !string.IsNullOrEmpty(data.Channel) && 
            !AllowedChannels.Contains(data.Channel, StringComparer.OrdinalIgnoreCase))
            return false;

        // Check user tiers
        if (AllowedUserTiers != null && AllowedUserTiers.Any() && 
            !string.IsNullOrEmpty(data.UserTier) && 
            !AllowedUserTiers.Contains(data.UserTier, StringComparer.OrdinalIgnoreCase))
            return false;

        // Check specific merchants
        if (SpecificMerchants != null && SpecificMerchants.Any() && 
            data.MerchantId.HasValue && 
            !SpecificMerchants.Contains(data.MerchantId.Value))
            return false;

        // Check time restrictions
        if (TimeRestrictions != null && !TimeRestrictions.IsSatisfiedBy(data.TransactionTime))
            return false;

        return true;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return MinAmount;
        yield return MaxAmount;
        
        if (AllowedChannels != null)
            foreach (var channel in AllowedChannels.OrderBy(c => c))
                yield return channel;
        
        if (AllowedUserTiers != null)
            foreach (var tier in AllowedUserTiers.OrderBy(t => t))
                yield return tier;
        
        if (SpecificMerchants != null)
            foreach (var merchant in SpecificMerchants.OrderBy(m => m))
                yield return merchant;
        
        yield return TimeRestrictions;
    }
}
