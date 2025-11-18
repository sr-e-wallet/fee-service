using FeeService.Domain.Aggregates;
using FeeService.Domain.Enums;
using FeeService.Domain.Repositories;
using FeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FeeService.Infrastructure.Repositories;

public class FeeRuleRepository : IFeeRuleRepository
{
    private readonly FeeServiceDbContext _context;

    public FeeRuleRepository(FeeServiceDbContext context)
    {
        _context = context;
    }

    public async Task<FeeRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.FeeRules
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<FeeRule>> GetActiveRulesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.FeeRules
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.Priority)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<FeeRule>> GetApplicableRulesAsync(
        FeeTargetEntity targetEntity,
        DateTime transactionTime,
        CancellationToken cancellationToken = default)
    {
        return await _context.FeeRules
            .Where(x => x.IsActive &&
                       (x.TargetEntity == targetEntity || x.TargetEntity == FeeTargetEntity.Transaction) &&
                       x.EffectiveFrom <= transactionTime &&
                       (x.EffectiveTo == null || x.EffectiveTo >= transactionTime))
            .OrderByDescending(x => x.Priority)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<FeeRule>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.FeeRules
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(FeeRule feeRule, CancellationToken cancellationToken = default)
    {
        await _context.FeeRules.AddAsync(feeRule, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(FeeRule feeRule, CancellationToken cancellationToken = default)
    {
        _context.FeeRules.Update(feeRule);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var feeRule = await GetByIdAsync(id, cancellationToken);
        if (feeRule != null)
        {
            _context.FeeRules.Remove(feeRule);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
