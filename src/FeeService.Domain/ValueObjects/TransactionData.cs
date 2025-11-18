using FeeService.Domain.Enums;

namespace FeeService.Domain.ValueObjects;

public class TransactionData
{
    public Guid TransactionId { get; set; }
    public TransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";
    public Guid? SenderAccountId { get; set; }
    public Guid? ReceiverAccountId { get; set; }
    public Guid? MerchantId { get; set; }
    public string? Channel { get; set; }
    public string? UserTier { get; set; }
    public DateTime TransactionTime { get; set; }

    public TransactionData()
    {
        TransactionTime = DateTime.UtcNow;
    }
}
