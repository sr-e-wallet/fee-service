using FeeService.Domain.Aggregates;
using FeeService.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeService.Infrastructure.Persistence.Configurations;

public class FeeCalculationConfiguration : IEntityTypeConfiguration<FeeCalculation>
{
    public void Configure(EntityTypeBuilder<FeeCalculation> builder)
    {
        builder.ToTable("fee_calculations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(x => x.TransactionId)
            .HasColumnName("transaction_id")
            .IsRequired();

        builder.Property(x => x.TransactionType)
            .HasColumnName("transaction_type")
            .HasMaxLength(50)
            .HasConversion(
                v => v.ToString(),
                v => (TransactionType)Enum.Parse(typeof(TransactionType), v))
            .IsRequired();

        builder.Property(x => x.TransactionAmount)
            .HasColumnName("transaction_amount")
            .HasColumnType("decimal(18,4)")
            .IsRequired();

        builder.Property(x => x.CalculatedFee)
            .HasColumnName("calculated_fee")
            .HasColumnType("decimal(18,4)")
            .IsRequired();

        builder.Property(x => x.Currency)
            .HasColumnName("currency")
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.FeeBreakdown)
            .HasColumnName("fee_breakdown")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.AppliedRuleId)
            .HasColumnName("applied_rule_id")
            .IsRequired();

        builder.Property(x => x.CalculationTimestamp)
            .HasColumnName("calculation_timestamp")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        builder.HasIndex(x => x.TransactionId).IsUnique();
        builder.HasIndex(x => x.AppliedRuleId);
        builder.HasIndex(x => x.CalculationTimestamp);

        builder.HasOne<FeeRule>()
            .WithMany()
            .HasForeignKey(x => x.AppliedRuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.DomainEvents);
    }
}
