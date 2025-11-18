using FeeService.Domain.Aggregates;
using FeeService.Domain.Repositories;
using FeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FeeService.Infrastructure.Repositories;

public class FeeCalculationRepository : IFeeCalculationRepository
{
    private readonly FeeServiceDbContext _context;

    public FeeCalculationRepository(FeeServiceDbContext context)
    {
        _context = context;
    }

    public async Task<FeeCalculation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.FeeCalculations
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<FeeCalculation?> GetByTransactionIdAsync(
        Guid transactionId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.FeeCalculations
            .FirstOrDefaultAsync(x => x.TransactionId == transactionId, cancellationToken);
    }

    public async Task<List<FeeCalculation>> GetByDateRangeAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        return await _context.FeeCalculations
            .Where(x => x.CalculationTimestamp >= from && x.CalculationTimestamp <= to)
            .OrderByDescending(x => x.CalculationTimestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(FeeCalculation feeCalculation, CancellationToken cancellationToken = default)
    {
        await _context.FeeCalculations.AddAsync(feeCalculation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
