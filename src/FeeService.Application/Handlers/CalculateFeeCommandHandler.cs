using FeeService.Application.Commands;
using FeeService.Domain.Aggregates;
using FeeService.Domain.Repositories;
using FeeService.Domain.ValueObjects;
using MediatR;

namespace FeeService.Application.Handlers;

public class CalculateFeeCommandHandler : IRequestHandler<CalculateFeeCommand, FeeCalculationResponse>
{
    private readonly IFeeRuleRepository _feeRuleRepository;
    private readonly IFeeCalculationRepository _feeCalculationRepository;

    public CalculateFeeCommandHandler(
        IFeeRuleRepository feeRuleRepository,
        IFeeCalculationRepository feeCalculationRepository)
    {
        _feeRuleRepository = feeRuleRepository;
        _feeCalculationRepository = feeCalculationRepository;
    }

    public async Task<FeeCalculationResponse> Handle(
        CalculateFeeCommand request, 
        CancellationToken cancellationToken)
    {
        // Create transaction data
        var transactionData = new TransactionData
        {
            TransactionId = request.TransactionId,
            TransactionType = request.TransactionType,
            Amount = request.Amount,
            Currency = request.Currency,
            SenderAccountId = request.SenderAccountId,
            ReceiverAccountId = request.ReceiverAccountId,
            MerchantId = request.MerchantId,
            Channel = request.Channel,
            UserTier = request.UserTier,
            TransactionTime = DateTime.UtcNow
        };

        // Get target entity from transaction type
        var targetEntity = MapTransactionTypeToTargetEntity(request.TransactionType);

        // Get applicable rules
        var applicableRules = await _feeRuleRepository.GetApplicableRulesAsync(
            targetEntity,
            transactionData.TransactionTime,
            cancellationToken);

        // Filter and sort by priority
        var matchingRules = applicableRules
            .Where(r => r.IsApplicable(transactionData))
            .OrderByDescending(r => r.Priority)
            .ToList();

        if (!matchingRules.Any())
            throw new InvalidOperationException("No applicable fee rule found for this transaction");

        // Apply the highest priority rule
        var selectedRule = matchingRules.First();
        var calculationResult = selectedRule.Calculate(transactionData);

        // Save calculation
        var feeCalculation = new FeeCalculation(
            request.TransactionId,
            request.TransactionType,
            request.Amount,
            request.Currency,
            calculationResult,
            selectedRule.Id);

        await _feeCalculationRepository.AddAsync(feeCalculation, cancellationToken);

        // Return response
        return new FeeCalculationResponse
        {
            CalculationId = feeCalculation.Id,
            CalculatedFee = feeCalculation.CalculatedFee,
            Currency = feeCalculation.Currency,
            AppliedRuleId = selectedRule.Id,
            RuleName = selectedRule.Name,
            CalculationDetails = calculationResult
        };
    }

    private Domain.Enums.FeeTargetEntity MapTransactionTypeToTargetEntity(Domain.Enums.TransactionType type)
    {
        return type switch
        {
            Domain.Enums.TransactionType.P2PTransfer => Domain.Enums.FeeTargetEntity.P2PTransfer,
            Domain.Enums.TransactionType.TopUp => Domain.Enums.FeeTargetEntity.TopUp,
            Domain.Enums.TransactionType.Withdrawal => Domain.Enums.FeeTargetEntity.Withdrawal,
            Domain.Enums.TransactionType.Payment => Domain.Enums.FeeTargetEntity.Payment,
            _ => Domain.Enums.FeeTargetEntity.Transaction
        };
    }
}
