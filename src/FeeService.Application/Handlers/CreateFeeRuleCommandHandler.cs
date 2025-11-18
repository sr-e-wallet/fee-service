using FeeService.Application.Commands;
using FeeService.Domain.Aggregates;
using FeeService.Domain.Repositories;
using MediatR;

namespace FeeService.Application.Handlers;

public class CreateFeeRuleCommandHandler : IRequestHandler<CreateFeeRuleCommand, Guid>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public CreateFeeRuleCommandHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<Guid> Handle(CreateFeeRuleCommand request, CancellationToken cancellationToken)
    {
        var feeRule = new FeeRule(
            request.Name,
            request.Description,
            request.RuleType,
            request.TargetEntity,
            request.Conditions,
            request.CalculationLogic,
            request.EffectiveFrom,
            request.EffectiveTo,
            request.Priority);

        await _feeRuleRepository.AddAsync(feeRule, cancellationToken);

        return feeRule.Id;
    }
}
