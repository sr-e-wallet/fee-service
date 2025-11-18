using FeeService.Domain.Common;

namespace FeeService.Domain.Events;

public class FeeRuleCreatedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public DateTime OccurredOn { get; }
    public Guid RuleId { get; }
    public string Name { get; }

    public FeeRuleCreatedEvent(Guid ruleId, string name)
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
        RuleId = ruleId;
        Name = name;
    }
}
