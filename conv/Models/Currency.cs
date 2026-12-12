namespace conv.Models;

public class Currency {
    public string CharCode { get; set; } = "";
    public string Name { get; set; } = "";
    public int Nominal { get; set; }
    public decimal Value { get; set; }

    public string DisplayName => $"{Name} ({CharCode})";
}