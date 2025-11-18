using FeeService.Domain.Common;

namespace FeeService.Domain.Events;

public class FeeCalculatedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public DateTime OccurredOn { get; }
    public Guid CalculationId { get; }
    public Guid TransactionId { get; }
    public decimal Amount { get; }
    public decimal CalculatedFee { get; }
    public string Currency { get; }
    public Guid AppliedRuleId { get; }

    public FeeCalculatedEvent(
        Guid calculationId,
        Guid transactionId,
        decimal amount,
        decimal calculatedFee,
        string currency,
        Guid appliedRuleId)
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
        CalculationId = calculationId;
        TransactionId = transactionId;
        Amount = amount;
        CalculatedFee = calculatedFee;
        Currency = currency;
        AppliedRuleId = appliedRuleId;
    }
}
