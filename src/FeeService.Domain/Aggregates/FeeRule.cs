using FeeService.Domain.Common;
using FeeService.Domain.Enums;
using FeeService.Domain.Events;
using FeeService.Domain.ValueObjects;

namespace FeeService.Domain.Aggregates;

public class FeeRule : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public FeeRuleType RuleType { get; private set; }
    public FeeTargetEntity TargetEntity { get; private set; }
    public FeeConditions Conditions { get; private set; } = null!;
    public FeeCalculationLogic CalculationLogic { get; private set; } = null!;
    public DateTime EffectiveFrom { get; private set; }
    public DateTime? EffectiveTo { get; private set; }
    public int Priority { get; private set; }
    public bool IsActive { get; private set; }

    private FeeRule() { }

    public FeeRule(
        string name,
        string description,
        FeeRuleType ruleType,
        FeeTargetEntity targetEntity,
        FeeConditions conditions,
        FeeCalculationLogic calculationLogic,
        DateTime effectiveFrom,
        DateTime? effectiveTo = null,
        int priority = 0)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
        RuleType = ruleType;
        TargetEntity = targetEntity;
        Conditions = conditions ?? throw new ArgumentNullException(nameof(conditions));
        CalculationLogic = calculationLogic ?? throw new ArgumentNullException(nameof(calculationLogic));
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        Priority = priority;
        IsActive = true;

        ValidateRule();
        AddDomainEvent(new FeeRuleCreatedEvent(Id, Name));
    }

    public bool IsApplicable(TransactionData data)
    {
        if (!IsActive)
            return false;

        if (!IsInEffectivePeriod(data.TransactionTime))
            return false;

        if (!IsTargetEntityMatched(data.TransactionType))
            return false;

        return Conditions.IsSatisfiedBy(data);
    }

    public FeeCalculationResult Calculate(TransactionData data)
    {
        if (!IsApplicable(data))
            throw new InvalidOperationException("Rule is not applicable to this transaction");

        return CalculationLogic.Type switch
        {
            FeeRuleType.Fixed => CalculateFixed(data),
            FeeRuleType.Percentage => CalculatePercentage(data),
            FeeRuleType.Tiered => CalculateTiered(data),
            FeeRuleType.Mixed => CalculateMixed(data),
            _ => throw new NotSupportedException($"Rule type {CalculationLogic.Type} is not supported")
        };
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateRule(
        string? name = null,
        string? description = null,
        FeeConditions? conditions = null,
        FeeCalculationLogic? calculationLogic = null,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null,
        int? priority = null)
    {
        if (name != null) Name = name;
        if (description != null) Description = description;
        if (conditions != null) Conditions = conditions;
        if (calculationLogic != null) CalculationLogic = calculationLogic;
        if (effectiveFrom.HasValue) EffectiveFrom = effectiveFrom.Value;
        if (effectiveTo.HasValue) EffectiveTo = effectiveTo;
        if (priority.HasValue) Priority = priority.Value;

        UpdatedAt = DateTime.UtcNow;
        ValidateRule();
    }

    private bool IsInEffectivePeriod(DateTime transactionTime)
    {
        if (transactionTime < EffectiveFrom)
            return false;

        if (EffectiveTo.HasValue && transactionTime > EffectiveTo.Value)
            return false;

        return true;
    }

    private bool IsTargetEntityMatched(TransactionType transactionType)
    {
        return TargetEntity switch
        {
            FeeTargetEntity.Transaction => true, // Applies to all
            FeeTargetEntity.P2PTransfer => transactionType == TransactionType.P2PTransfer,
            FeeTargetEntity.TopUp => transactionType == TransactionType.TopUp,
            FeeTargetEntity.Withdrawal => transactionType == TransactionType.Withdrawal,
            FeeTargetEntity.Payment => transactionType == TransactionType.Payment,
            _ => false
        };
    }

    private FeeCalculationResult CalculateFixed(TransactionData data)
    {
        var result = new FeeCalculationResult(
            CalculationLogic.FixedAmount!.Value,
            "Fixed");

        result.AddBreakdownItem("fixedAmount", CalculationLogic.FixedAmount.Value);
        result.AddBreakdownItem("transactionAmount", data.Amount);

        return result;
    }

    private FeeCalculationResult CalculatePercentage(TransactionData data)
    {
        var fee = data.Amount * CalculationLogic.PercentageRate!.Value;

        // Apply min/max constraints
        if (CalculationLogic.MinFee.HasValue && fee < CalculationLogic.MinFee.Value)
            fee = CalculationLogic.MinFee.Value;

        if (CalculationLogic.MaxFee.HasValue && fee > CalculationLogic.MaxFee.Value)
            fee = CalculationLogic.MaxFee.Value;

        var result = new FeeCalculationResult(fee, "Percentage");
        result.AddBreakdownItem("transactionAmount", data.Amount);
        result.AddBreakdownItem("rate", CalculationLogic.PercentageRate.Value);
        result.AddBreakdownItem("calculatedFee", data.Amount * CalculationLogic.PercentageRate.Value);
        result.AddBreakdownItem("minFee", CalculationLogic.MinFee);
        result.AddBreakdownItem("maxFee", CalculationLogic.MaxFee);
        result.AddBreakdownItem("finalFee", fee);

        return result;
    }

    private FeeCalculationResult CalculateTiered(TransactionData data)
    {
        var tier = CalculationLogic.Tiers!.FirstOrDefault(t => t.IsInRange(data.Amount));
        
        if (tier == null)
            throw new InvalidOperationException("No matching tier found for amount");

        var fee = data.Amount * tier.Rate;

        var result = new FeeCalculationResult(fee, "Tiered");
        result.AddBreakdownItem("transactionAmount", data.Amount);
        result.AddBreakdownItem("tierMin", tier.Min);
        result.AddBreakdownItem("tierMax", tier.Max);
        result.AddBreakdownItem("tierRate", tier.Rate);
        result.AddBreakdownItem("calculatedFee", fee);

        return result;
    }

    private FeeCalculationResult CalculateMixed(TransactionData data)
    {
        var fixedPart = CalculationLogic.FixedAmount!.Value;
        var percentagePart = data.Amount * CalculationLogic.PercentageRate!.Value;
        var totalFee = fixedPart + percentagePart;

        // Apply min/max constraints
        if (CalculationLogic.MinFee.HasValue && totalFee < CalculationLogic.MinFee.Value)
            totalFee = CalculationLogic.MinFee.Value;

        if (CalculationLogic.MaxFee.HasValue && totalFee > CalculationLogic.MaxFee.Value)
            totalFee = CalculationLogic.MaxFee.Value;

        var result = new FeeCalculationResult(totalFee, "Mixed");
        result.AddBreakdownItem("transactionAmount", data.Amount);
        result.AddBreakdownItem("fixedAmount", fixedPart);
        result.AddBreakdownItem("percentageRate", CalculationLogic.PercentageRate.Value);
        result.AddBreakdownItem("percentageAmount", percentagePart);
        result.AddBreakdownItem("totalBeforeConstraints", fixedPart + percentagePart);
        result.AddBreakdownItem("minFee", CalculationLogic.MinFee);
        result.AddBreakdownItem("maxFee", CalculationLogic.MaxFee);
        result.AddBreakdownItem("finalFee", totalFee);

        return result;
    }

    private void ValidateRule()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Rule name cannot be empty");

        if (EffectiveTo.HasValue && EffectiveTo.Value <= EffectiveFrom)
            throw new ArgumentException("EffectiveTo must be after EffectiveFrom");

        // Validate calculation logic matches rule type
        switch (RuleType)
        {
            case FeeRuleType.Fixed:
                if (!CalculationLogic.FixedAmount.HasValue)
                    throw new ArgumentException("Fixed rule must have FixedAmount");
                break;

            case FeeRuleType.Percentage:
                if (!CalculationLogic.PercentageRate.HasValue)
                    throw new ArgumentException("Percentage rule must have PercentageRate");
                break;

            case FeeRuleType.Tiered:
                if (CalculationLogic.Tiers == null || !CalculationLogic.Tiers.Any())
                    throw new ArgumentException("Tiered rule must have Tiers");
                break;

            case FeeRuleType.Mixed:
                if (!CalculationLogic.FixedAmount.HasValue || !CalculationLogic.PercentageRate.HasValue)
                    throw new ArgumentException("Mixed rule must have both FixedAmount and PercentageRate");
                break;
        }
    }
}
