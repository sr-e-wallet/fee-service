using FeeService.Domain.Aggregates;
using FeeService.Domain.Enums;
using FeeService.Domain.ValueObjects;
using FeeService.Infrastructure.Persistence;

namespace FeeService.Infrastructure.Data;

public static class FeeServiceDataSeeder
{
    public static async Task SeedAsync(FeeServiceDbContext context)
    {
        if (context.FeeRules.Any())
            return; // Already seeded

        // 1. Fixed Fee for P2P Transfers
        var p2pFixedFeeRule = new FeeRule(
            "P2P Transfer Fixed Fee",
            "Fixed 1,000 VND fee for P2P transfers under 1 million",
            FeeRuleType.Fixed,
            FeeTargetEntity.P2PTransfer,
            new FeeConditions(
                minAmount: 1000,
                maxAmount: 1000000,
                allowedChannels: new List<string> { "WEB", "MOBILE", "ATM" }
            ),
            FeeCalculationLogic.CreateFixed(1000),
            effectiveFrom: DateTime.UtcNow.AddDays(-30),
            priority: 10
        );

        // 2. Percentage Fee for Payments
        var paymentPercentageFeeRule = new FeeRule(
            "Payment Percentage Fee",
            "1% fee for payments with min 1,000 and max 50,000 VND",
            FeeRuleType.Percentage,
            FeeTargetEntity.Payment,
            new FeeConditions(
                minAmount: 10000,
                allowedChannels: new List<string> { "WEB", "MOBILE" }
            ),
            FeeCalculationLogic.CreatePercentage(
                rate: 0.01m,
                minFee: 1000,
                maxFee: 50000
            ),
            effectiveFrom: DateTime.UtcNow.AddDays(-30),
            priority: 5
        );

        // 3. Tiered Fee for Withdrawals
        var withdrawalTieredFeeRule = new FeeRule(
            "Withdrawal Tiered Fee",
            "Tiered fee based on withdrawal amount",
            FeeRuleType.Tiered,
            FeeTargetEntity.Withdrawal,
            new FeeConditions(minAmount: 100000),
            FeeCalculationLogic.CreateTiered(new List<FeeTier>
            {
                new FeeTier(min: 0, max: 1000000, rate: 0.005m),
                new FeeTier(min: 1000001, max: 5000000, rate: 0.003m),
                new FeeTier(min: 5000001, max: null, rate: 0.001m)
            }),
            effectiveFrom: DateTime.UtcNow.AddDays(-30),
            priority: 8
        );

        // 4. Mixed Fee for Top-Ups
        var topUpMixedFeeRule = new FeeRule(
            "TopUp Mixed Fee",
            "500 VND fixed + 0.5% for top-ups",
            FeeRuleType.Mixed,
            FeeTargetEntity.TopUp,
            new FeeConditions(
                minAmount: 50000,
                allowedChannels: new List<string> { "WEB", "MOBILE" }
            ),
            FeeCalculationLogic.CreateMixed(
                fixedAmount: 500,
                percentageRate: 0.005m,
                minFee: 1000,
                maxFee: 20000
            ),
            effectiveFrom: DateTime.UtcNow.AddDays(-30),
            priority: 7
        );

        // 5. VIP User P2P (Higher Priority)
        var vipP2PFeeRule = new FeeRule(
            "VIP P2P Transfer Fee",
            "Reduced fee for GOLD and PLATINUM users",
            FeeRuleType.Fixed,
            FeeTargetEntity.P2PTransfer,
            new FeeConditions(
                minAmount: 1000,
                allowedUserTiers: new List<string> { "GOLD", "PLATINUM" }
            ),
            FeeCalculationLogic.CreateFixed(500),
            effectiveFrom: DateTime.UtcNow.AddDays(-30),
            priority: 20 // Higher priority than regular P2P
        );

        // 6. Weekend Special Fee
        var weekendSpecialFeeRule = new FeeRule(
            "Weekend Payment Discount",
            "Reduced fee for weekend payments",
            FeeRuleType.Percentage,
            FeeTargetEntity.Payment,
            new FeeConditions(
                minAmount: 10000,
                timeRestrictions: new TimeRestriction(
                    dayOfWeek: new List<int> { 6, 7 }, // Saturday, Sunday
                    startTime: null,
                    endTime: null
                )
            ),
            FeeCalculationLogic.CreatePercentage(
                rate: 0.005m, // 0.5% instead of 1%
                minFee: 500,
                maxFee: 25000
            ),
            effectiveFrom: DateTime.UtcNow.AddDays(-30),
            priority: 15 // Higher priority than regular payment fee
        );

        // Add all rules to context
        await context.FeeRules.AddRangeAsync(new[]
        {
            p2pFixedFeeRule,
            paymentPercentageFeeRule,
            withdrawalTieredFeeRule,
            topUpMixedFeeRule,
            vipP2PFeeRule,
            weekendSpecialFeeRule
        });

        // Add sample commission rule
        var defaultCommissionRule = new CommissionRule(
            "Default Commission Distribution",
            new List<CommissionDistribution>
            {
                new CommissionDistribution(
                    stakeholderId: Guid.NewGuid(),
                    stakeholderType: StakeholderType.System,
                    amount: 0,
                    percentage: 0.7m // 70%
                ),
                new CommissionDistribution(
                    stakeholderId: Guid.NewGuid(),
                    stakeholderType: StakeholderType.Partner,
                    amount: 0,
                    percentage: 0.2m // 20%
                ),
                new CommissionDistribution(
                    stakeholderId: Guid.NewGuid(),
                    stakeholderType: StakeholderType.Agent,
                    amount: 0,
                    percentage: 0.1m // 10%
                )
            },
            "70% System - 20% Partner - 10% Agent",
            effectiveFrom: DateTime.UtcNow.AddDays(-30)
        );

        await context.CommissionRules.AddAsync(defaultCommissionRule);

        await context.SaveChangesAsync();
    }
}
