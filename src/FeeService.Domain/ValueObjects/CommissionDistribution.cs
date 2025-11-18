using FeeService.Domain.Common;
using FeeService.Domain.Enums;

namespace FeeService.Domain.ValueObjects;

public class CommissionDistribution : ValueObject
{
    public Guid StakeholderId { get; private set; }
    public StakeholderType StakeholderType { get; private set; }
    public decimal Amount { get; private set; }
    public decimal Percentage { get; private set; }

    private CommissionDistribution() { }

    public CommissionDistribution(
        Guid stakeholderId,
        StakeholderType stakeholderType,
        decimal amount,
        decimal percentage)
    {
        if (percentage < 0 || percentage > 1)
            throw new ArgumentException("Percentage must be between 0 and 1");

        StakeholderId = stakeholderId;
        StakeholderType = stakeholderType;
        Amount = amount;
        Percentage = percentage;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StakeholderId;
        yield return StakeholderType;
        yield return Amount;
        yield return Percentage;
    }
}
