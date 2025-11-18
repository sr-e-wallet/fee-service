using FeeService.Application.Commands;
using FeeService.Domain.Repositories;
using MediatR;

namespace FeeService.Application.Handlers;

public class UpdateFeeRuleCommandHandler : IRequestHandler<UpdateFeeRuleCommand, bool>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public UpdateFeeRuleCommandHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<bool> Handle(UpdateFeeRuleCommand request, CancellationToken cancellationToken)
    {
        var feeRule = await _feeRuleRepository.GetByIdAsync(request.RuleId, cancellationToken);
        
        if (feeRule == null)
            return false;

        feeRule.UpdateRule(
            request.Name,
            request.Description,
            request.Conditions,
            request.CalculationLogic,
            request.EffectiveFrom,
            request.EffectiveTo,
            request.Priority);

        await _feeRuleRepository.UpdateAsync(feeRule, cancellationToken);

        return true;
    }
}

public class ActivateFeeRuleCommandHandler : IRequestHandler<ActivateFeeRuleCommand, bool>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public ActivateFeeRuleCommandHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<bool> Handle(ActivateFeeRuleCommand request, CancellationToken cancellationToken)
    {
        var feeRule = await _feeRuleRepository.GetByIdAsync(request.RuleId, cancellationToken);
        
        if (feeRule == null)
            return false;

        feeRule.Activate();
        await _feeRuleRepository.UpdateAsync(feeRule, cancellationToken);

        return true;
    }
}

public class DeactivateFeeRuleCommandHandler : IRequestHandler<DeactivateFeeRuleCommand, bool>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public DeactivateFeeRuleCommandHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<bool> Handle(DeactivateFeeRuleCommand request, CancellationToken cancellationToken)
    {
        var feeRule = await _feeRuleRepository.GetByIdAsync(request.RuleId, cancellationToken);
        
        if (feeRule == null)
            return false;

        feeRule.Deactivate();
        await _feeRuleRepository.UpdateAsync(feeRule, cancellationToken);

        return true;
    }
}

public class DeleteFeeRuleCommandHandler : IRequestHandler<DeleteFeeRuleCommand, bool>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public DeleteFeeRuleCommandHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<bool> Handle(DeleteFeeRuleCommand request, CancellationToken cancellationToken)
    {
        await _feeRuleRepository.DeleteAsync(request.RuleId, cancellationToken);
        return true;
    }
}
