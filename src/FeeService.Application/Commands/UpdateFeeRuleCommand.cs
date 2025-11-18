using FeeService.Domain.ValueObjects;
using MediatR;

namespace FeeService.Application.Commands;

public record UpdateFeeRuleCommand(
    Guid RuleId,
    string? Name = null,
    string? Description = null,
    FeeConditions? Conditions = null,
    FeeCalculationLogic? CalculationLogic = null,
    DateTime? EffectiveFrom = null,
    DateTime? EffectiveTo = null,
    int? Priority = null) : IRequest<bool>;
