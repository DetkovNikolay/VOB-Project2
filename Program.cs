using project2_VOB.Interfaces;
using project2_VOB.Providers;
using project2_VOB.Logic;

Console.WriteLine("=== Kalkulačka křížového kurzu: CZK -> KZT ===");
Console.WriteLine("Získávání dat z nezávislých zdrojů...\n");

using var httpClient = new HttpClient();

IExchangeRateProvider czkProvider = new CzkRateProvider(httpClient);
IExchangeRateProvider kztProvider = new KztRateProvider(httpClient);

var calculator = new CrossRateCalculator(czkProvider, kztProvider);

try
{
    decimal crossRate = await calculator.CalculateCzkToKztAsync();
    
    Console.WriteLine($"Úspěšně dokončeno! Aktuální křížový kurz:");
    Console.WriteLine($"1 CZK = {crossRate:F2} KZT");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"[Chyba sítě]: Nepodařilo se připojit k serveru API.\nDetaily: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"[Systémová chyba]: Něco se pokazilo.\nDetaily: {ex.Message}");
}

Console.WriteLine("\nStiskněte libovolnou klávesu pro ukončení...");
Console.ReadKey();