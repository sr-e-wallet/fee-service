using FeeService.Domain.Aggregates;

namespace FeeService.Domain.Repositories;

public interface IFeeCalculationRepository
{
    Task<FeeCalculation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FeeCalculation?> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken = default);
    Task<List<FeeCalculation>> GetByDateRangeAsync(
        DateTime from, 
        DateTime to, 
        CancellationToken cancellationToken = default);
    Task AddAsync(FeeCalculation feeCalculation, CancellationToken cancellationToken = default);
}
