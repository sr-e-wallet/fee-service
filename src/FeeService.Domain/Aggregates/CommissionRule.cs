using FeeService.Domain.Common;
using FeeService.Domain.Events;
using FeeService.Domain.ValueObjects;
using System.Text.Json;

namespace FeeService.Domain.Aggregates;

public class CommissionRule : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Stakeholders { get; private set; } = string.Empty; // JSON
    public string DistributionFormula { get; private set; } = string.Empty; // JSON
    public DateTime EffectiveFrom { get; private set; }
    public DateTime? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; }

    private CommissionRule() { }

    public CommissionRule(
        string name,
        List<CommissionDistribution> stakeholders,
        string distributionFormula,
        DateTime effectiveFrom,
        DateTime? effectiveTo = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Stakeholders = JsonSerializer.Serialize(stakeholders);
        DistributionFormula = distributionFormula ?? throw new ArgumentNullException(nameof(distributionFormula));
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        IsActive = true;

        ValidateDistribution(stakeholders);
    }

    public List<CommissionDistribution> CalculateDistribution(decimal feeAmount)
    {
        var stakeholders = JsonSerializer.Deserialize<List<CommissionDistribution>>(Stakeholders);
        
        if (stakeholders == null || !stakeholders.Any())
            return new List<CommissionDistribution>();

        var distributions = new List<CommissionDistribution>();
        
        foreach (var stakeholder in stakeholders)
        {
            var amount = feeAmount * stakeholder.Percentage;
            distributions.Add(new CommissionDistribution(
                stakeholder.StakeholderId,
                stakeholder.StakeholderType,
                amount,
                stakeholder.Percentage));
        }

        return distributions;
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

    private void ValidateDistribution(List<CommissionDistribution> stakeholders)
    {
        if (stakeholders == null || !stakeholders.Any())
            throw new ArgumentException("Stakeholders cannot be empty");

        var totalPercentage = stakeholders.Sum(s => s.Percentage);
        if (Math.Abs(totalPercentage - 1.0m) > 0.0001m)
            throw new ArgumentException($"Total percentage must equal 100%, got {totalPercentage * 100}%");
    }
}
