using FeeService.Domain.Aggregates;
using FeeService.Domain.Enums;
using FeeService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace FeeService.Infrastructure.Persistence.Configurations;

public class FeeRuleConfiguration : IEntityTypeConfiguration<FeeRule>
{
    public void Configure(EntityTypeBuilder<FeeRule> builder)
    {
        builder.ToTable("fee_rules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(x => x.RuleType)
            .HasColumnName("rule_type")
            .HasMaxLength(50)
            .HasConversion(
                v => v.ToString(),
                v => (FeeRuleType)Enum.Parse(typeof(FeeRuleType), v))
            .IsRequired();

        builder.Property(x => x.TargetEntity)
            .HasColumnName("target_entity")
            .HasMaxLength(50)
            .HasConversion(
                v => v.ToString(),
                v => (FeeTargetEntity)Enum.Parse(typeof(FeeTargetEntity), v))
            .IsRequired();

        builder.Property(x => x.Conditions)
            .HasColumnName("conditions")
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<FeeConditions>(v, (JsonSerializerOptions?)null)!)
            .IsRequired();

        builder.Property(x => x.CalculationLogic)
            .HasColumnName("calculation_logic")
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<FeeCalculationLogic>(v, (JsonSerializerOptions?)null)!)
            .IsRequired();

        builder.Property(x => x.EffectiveFrom)
            .HasColumnName("effective_from")
            .IsRequired();

        builder.Property(x => x.EffectiveTo)
            .HasColumnName("effective_to");

        builder.Property(x => x.Priority)
            .HasColumnName("priority")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        builder.HasIndex(x => x.RuleType);
        builder.HasIndex(x => x.TargetEntity);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => new { x.EffectiveFrom, x.EffectiveTo });

        builder.Ignore(x => x.DomainEvents);
    }
}
