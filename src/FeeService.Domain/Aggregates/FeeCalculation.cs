using FeeService.Domain.Common;
using FeeService.Domain.Enums;
using FeeService.Domain.Events;
using FeeService.Domain.ValueObjects;
using System.Text.Json;

namespace FeeService.Domain.Aggregates;

public class FeeCalculation : AggregateRoot
{
    public Guid TransactionId { get; private set; }
    public TransactionType TransactionType { get; private set; }
    public decimal TransactionAmount { get; private set; }
    public decimal CalculatedFee { get; private set; }
    public string Currency { get; private set; } = "VND";
    public string FeeBreakdown { get; private set; } = string.Empty;
    public Guid AppliedRuleId { get; private set; }
    public DateTime CalculationTimestamp { get; private set; }

    private FeeCalculation() { }

    public FeeCalculation(
        Guid transactionId,
        TransactionType transactionType,
        decimal transactionAmount,
        string currency,
        FeeCalculationResult calculationResult,
        Guid appliedRuleId)
    {
        TransactionId = transactionId;
        TransactionType = transactionType;
        TransactionAmount = transactionAmount;
        CalculatedFee = calculationResult.CalculatedFee;
        Currency = currency;
        FeeBreakdown = JsonSerializer.Serialize(new
        {
            calculationResult.CalculationMethod,
            calculationResult.Breakdown,
            calculatedAt = DateTime.UtcNow
        });
        AppliedRuleId = appliedRuleId;
        CalculationTimestamp = DateTime.UtcNow;

        AddDomainEvent(new FeeCalculatedEvent(
            Id,
            transactionId,
            transactionAmount,
            CalculatedFee,
            currency,
            appliedRuleId));
    }

    public Dictionary<string, object>? GetBreakdownDetails()
    {
        if (string.IsNullOrEmpty(FeeBreakdown))
            return null;

        return JsonSerializer.Deserialize<Dictionary<string, object>>(FeeBreakdown);
    }
}
