using FeeService.Domain.Aggregates;
using FeeService.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace FeeService.Infrastructure.Persistence;

public class FeeServiceDbContext : DbContext
{
    public FeeServiceDbContext(DbContextOptions<FeeServiceDbContext> options)
        : base(options)
    {
    }

    public DbSet<FeeRule> FeeRules { get; set; } = null!;
    public DbSet<FeeCalculation> FeeCalculations { get; set; } = null!;
    public DbSet<CommissionRule> CommissionRules { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new FeeRuleConfiguration());
        modelBuilder.ApplyConfiguration(new FeeCalculationConfiguration());
        modelBuilder.ApplyConfiguration(new CommissionRuleConfiguration());
    }
}
