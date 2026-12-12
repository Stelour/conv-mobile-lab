namespace conv.Models;

public class ConverterState
{
    public DateTime SelectedDate { get; set; }

    public ExchangeRates Rates { get; set; } = new();

    public string FirstCurrencyCode { get; set; } = "RUB";
    public string SecondCurrencyCode { get; set; } = "USD";

    public string FirstAmount { get; set; } = "1";
    public string SecondAmount { get; set; } = "";

    public bool FromFirst { get; set; } = true;
}