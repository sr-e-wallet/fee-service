using FeeService.Domain.Aggregates;
using MediatR;

namespace FeeService.Application.Queries;

public record GetFeeCalculationByIdQuery(Guid CalculationId) : IRequest<FeeCalculation?>;

public record GetFeeCalculationByTransactionIdQuery(Guid TransactionId) : IRequest<FeeCalculation?>;

public record GetFeeCalculationsByDateRangeQuery(
    DateTime From,
    DateTime To) : IRequest<List<FeeCalculation>>;
