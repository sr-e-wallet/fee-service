using FeeService.Domain.Aggregates;
using FeeService.Domain.Enums;

namespace FeeService.Domain.Repositories;

public interface IFeeRuleRepository
{
    Task<FeeRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<FeeRule>> GetActiveRulesAsync(CancellationToken cancellationToken = default);
    Task<List<FeeRule>> GetApplicableRulesAsync(
        FeeTargetEntity targetEntity, 
        DateTime transactionTime,
        CancellationToken cancellationToken = default);
    Task<List<FeeRule>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(FeeRule feeRule, CancellationToken cancellationToken = default);
    Task UpdateAsync(FeeRule feeRule, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
