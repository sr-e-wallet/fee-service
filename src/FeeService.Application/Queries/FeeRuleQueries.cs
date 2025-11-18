using FeeService.Domain.Aggregates;
using MediatR;

namespace FeeService.Application.Queries;

public record GetFeeRuleByIdQuery(Guid RuleId) : IRequest<FeeRule?>;

public record GetAllFeeRulesQuery : IRequest<List<FeeRule>>;

public record GetActiveFeeRulesQuery : IRequest<List<FeeRule>>;
