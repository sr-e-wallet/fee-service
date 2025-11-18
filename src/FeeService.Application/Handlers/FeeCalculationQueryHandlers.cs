using FeeService.Application.Queries;
using FeeService.Domain.Aggregates;
using FeeService.Domain.Repositories;
using MediatR;

namespace FeeService.Application.Handlers;

public class GetFeeCalculationByIdQueryHandler : IRequestHandler<GetFeeCalculationByIdQuery, FeeCalculation?>
{
    private readonly IFeeCalculationRepository _feeCalculationRepository;

    public GetFeeCalculationByIdQueryHandler(IFeeCalculationRepository feeCalculationRepository)
    {
        _feeCalculationRepository = feeCalculationRepository;
    }

    public async Task<FeeCalculation?> Handle(GetFeeCalculationByIdQuery request, CancellationToken cancellationToken)
    {
        return await _feeCalculationRepository.GetByIdAsync(request.CalculationId, cancellationToken);
    }
}

public class GetFeeCalculationByTransactionIdQueryHandler : IRequestHandler<GetFeeCalculationByTransactionIdQuery, FeeCalculation?>
{
    private readonly IFeeCalculationRepository _feeCalculationRepository;

    public GetFeeCalculationByTransactionIdQueryHandler(IFeeCalculationRepository feeCalculationRepository)
    {
        _feeCalculationRepository = feeCalculationRepository;
    }

    public async Task<FeeCalculation?> Handle(GetFeeCalculationByTransactionIdQuery request, CancellationToken cancellationToken)
    {
        return await _feeCalculationRepository.GetByTransactionIdAsync(request.TransactionId, cancellationToken);
    }
}

public class GetFeeCalculationsByDateRangeQueryHandler : IRequestHandler<GetFeeCalculationsByDateRangeQuery, List<FeeCalculation>>
{
    private readonly IFeeCalculationRepository _feeCalculationRepository;

    public GetFeeCalculationsByDateRangeQueryHandler(IFeeCalculationRepository feeCalculationRepository)
    {
        _feeCalculationRepository = feeCalculationRepository;
    }

    public async Task<List<FeeCalculation>> Handle(GetFeeCalculationsByDateRangeQuery request, CancellationToken cancellationToken)
    {
        return await _feeCalculationRepository.GetByDateRangeAsync(request.From, request.To, cancellationToken);
    }
}
