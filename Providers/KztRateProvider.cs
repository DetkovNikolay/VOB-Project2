using System.Net.Http.Json;
using project2_VOB.Interfaces;
using project2_VOB.Models;

namespace project2_VOB.Providers;

public class KztRateProvider : IExchangeRateProvider
{
    private readonly HttpClient _httpClient;

    public KztRateProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetRateToEurAsync()
    {
        var response = await _httpClient.GetAsync("https://open.er-api.com/v6/latest/EUR");
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<ExchangeRateResponse>();
        if (data == null || !data.Rates.ContainsKey("KZT"))
            throw new Exception("Nepodařilo se najít kurz KZT v odpovědi API.");

        return data.Rates["KZT"];
    }
}