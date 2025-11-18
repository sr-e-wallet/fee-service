using FeeService.Domain.Enums;
using FeeService.Domain.ValueObjects;
using MediatR;

namespace FeeService.Application.Commands;

public record CalculateFeeCommand(
    Guid TransactionId,
    TransactionType TransactionType,
    decimal Amount,
    string Currency = "VND",
    Guid? SenderAccountId = null,
    Guid? ReceiverAccountId = null,
    Guid? MerchantId = null,
    string? Channel = null,
    string? UserTier = null) : IRequest<FeeCalculationResponse>;

public class FeeCalculationResponse
{
    public Guid CalculationId { get; set; }
    public decimal CalculatedFee { get; set; }
    public string Currency { get; set; } = "VND";
    public Guid AppliedRuleId { get; set; }
    public string RuleName { get; set; } = string.Empty;
    public FeeCalculationResult? CalculationDetails { get; set; }
}
