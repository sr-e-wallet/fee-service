using FeeService.Application.Queries;
using FeeService.Domain.Aggregates;
using FeeService.Domain.Repositories;
using MediatR;

namespace FeeService.Application.Handlers;

public class GetFeeRuleByIdQueryHandler : IRequestHandler<GetFeeRuleByIdQuery, FeeRule?>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public GetFeeRuleByIdQueryHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<FeeRule?> Handle(GetFeeRuleByIdQuery request, CancellationToken cancellationToken)
    {
        return await _feeRuleRepository.GetByIdAsync(request.RuleId, cancellationToken);
    }
}

public class GetAllFeeRulesQueryHandler : IRequestHandler<GetAllFeeRulesQuery, List<FeeRule>>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public GetAllFeeRulesQueryHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<List<FeeRule>> Handle(GetAllFeeRulesQuery request, CancellationToken cancellationToken)
    {
        return await _feeRuleRepository.GetAllAsync(cancellationToken);
    }
}

public class GetActiveFeeRulesQueryHandler : IRequestHandler<GetActiveFeeRulesQuery, List<FeeRule>>
{
    private readonly IFeeRuleRepository _feeRuleRepository;

    public GetActiveFeeRulesQueryHandler(IFeeRuleRepository feeRuleRepository)
    {
        _feeRuleRepository = feeRuleRepository;
    }

    public async Task<List<FeeRule>> Handle(GetActiveFeeRulesQuery request, CancellationToken cancellationToken)
    {
        return await _feeRuleRepository.GetActiveRulesAsync(cancellationToken);
    }
}
