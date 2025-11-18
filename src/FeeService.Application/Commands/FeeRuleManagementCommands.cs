using MediatR;

namespace FeeService.Application.Commands;

public record ActivateFeeRuleCommand(Guid RuleId) : IRequest<bool>;

public record DeactivateFeeRuleCommand(Guid RuleId) : IRequest<bool>;

public record DeleteFeeRuleCommand(Guid RuleId) : IRequest<bool>;
