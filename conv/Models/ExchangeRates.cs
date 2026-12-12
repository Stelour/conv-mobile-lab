namespace conv.Models;

public class ExchangeRates
{
    public DateTimeOffset Date { get; set; }

    public Dictionary<string, Currency> Valute { get; set; } = new();
}