using FeeService.Domain.Common;

namespace FeeService.Domain.Events;

public class CommissionDistributedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public DateTime OccurredOn { get; }
    public Guid FeeCalculationId { get; }
    public decimal TotalCommission { get; }
    public int StakeholderCount { get; }

    public CommissionDistributedEvent(
        Guid feeCalculationId,
        decimal totalCommission,
        int stakeholderCount)
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
        FeeCalculationId = feeCalculationId;
        TotalCommission = totalCommission;
        StakeholderCount = stakeholderCount;
    }
}
