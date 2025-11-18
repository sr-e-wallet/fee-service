namespace FeeService.Domain.ValueObjects;

public class FeeCalculationResult
{
    public decimal CalculatedFee { get; set; }
    public Dictionary<string, object> Breakdown { get; set; } = new();
    public string CalculationMethod { get; set; } = string.Empty;

    public FeeCalculationResult() { }

    public FeeCalculationResult(decimal calculatedFee, string calculationMethod)
    {
        CalculatedFee = calculatedFee;
        CalculationMethod = calculationMethod;
    }

    public void AddBreakdownItem(string key, object value)
    {
        Breakdown[key] = value;
    }
}
