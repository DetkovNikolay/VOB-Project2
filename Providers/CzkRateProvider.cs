using System.Net.Http.Json;
using project2_VOB.Interfaces;
using project2_VOB.Models;

namespace project2_VOB.Providers;

public class CzkRateProvider : IExchangeRateProvider
{
    private readonly HttpClient _httpClient;

    public CzkRateProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetRateToEurAsync()
    {
        var response = await _httpClient.GetAsync("https://www.floatrates.com/daily/eur.json");
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<FloatRatesResponse>();
        if (data == null || data.Czk.Rate == 0)
            throw new Exception("Nepodařilo se najít kurz CZK v odpovědi API.");

        return data.Czk.Rate;
    }
}