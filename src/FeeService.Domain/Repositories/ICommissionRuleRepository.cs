using FeeService.Domain.Aggregates;

namespace FeeService.Domain.Repositories;

public interface ICommissionRuleRepository
{
    Task<CommissionRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CommissionRule?> GetActiveRuleAsync(CancellationToken cancellationToken = default);
    Task<List<CommissionRule>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(CommissionRule commissionRule, CancellationToken cancellationToken = default);
    Task UpdateAsync(CommissionRule commissionRule, CancellationToken cancellationToken = default);
}
