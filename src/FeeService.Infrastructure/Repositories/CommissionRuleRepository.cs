using FeeService.Domain.Aggregates;
using FeeService.Domain.Repositories;
using FeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FeeService.Infrastructure.Repositories;

public class CommissionRuleRepository : ICommissionRuleRepository
{
    private readonly FeeServiceDbContext _context;

    public CommissionRuleRepository(FeeServiceDbContext context)
    {
        _context = context;
    }

    public async Task<CommissionRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.CommissionRules
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<CommissionRule?> GetActiveRuleAsync(CancellationToken cancellationToken = default)
    {
        return await _context.CommissionRules
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<CommissionRule>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.CommissionRules
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(CommissionRule commissionRule, CancellationToken cancellationToken = default)
    {
        await _context.CommissionRules.AddAsync(commissionRule, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(CommissionRule commissionRule, CancellationToken cancellationToken = default)
    {
        _context.CommissionRules.Update(commissionRule);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
