using FeeService.Domain.Enums;
using FeeService.Domain.ValueObjects;
using MediatR;

namespace FeeService.Application.Commands;

public record CreateFeeRuleCommand(
    string Name,
    string Description,
    FeeRuleType RuleType,
    FeeTargetEntity TargetEntity,
    FeeConditions Conditions,
    FeeCalculationLogic CalculationLogic,
    DateTime EffectiveFrom,
    DateTime? EffectiveTo = null,
    int Priority = 0) : IRequest<Guid>;
