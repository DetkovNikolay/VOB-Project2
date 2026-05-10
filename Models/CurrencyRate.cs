using System.Text.Json.Serialization;

namespace project2_VOB.Models;

//api kzt
public class ExchangeRateResponse
{
    [JsonPropertyName("rates")]
    public Dictionary<string, decimal> Rates { get; set; } = new();
}

//api czk
public class FloatRatesResponse
{
    [JsonPropertyName("czk")]
    public FloatRateItem Czk { get; set; } = new();
}

public class FloatRateItem
{
    [JsonPropertyName("rate")]
    public decimal Rate { get; set; }
}