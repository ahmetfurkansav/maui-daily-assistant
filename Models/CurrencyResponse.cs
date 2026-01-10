public class RateValue
{
    public string Satış { get; set; }
}

public class CurrencyResponse
{
    public RateValue USD { get; set; }
    public RateValue EUR { get; set; }
    public RateValue GBP { get; set; }

    public RateValue GA { get; set; }   // Gram Altın
    public RateValue C { get; set; }    // Çeyrek Altın
    public RateValue GAG { get; set; }  // Gümüş
}
