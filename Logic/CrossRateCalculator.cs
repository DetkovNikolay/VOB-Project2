using project2_VOB.Interfaces;

namespace project2_VOB.Logic;

public class CrossRateCalculator
{
    private readonly IExchangeRateProvider _czkProvider;
    private readonly IExchangeRateProvider _kztProvider;

    public CrossRateCalculator(IExchangeRateProvider czkProvider, IExchangeRateProvider kztProvider)
    {
        _czkProvider = czkProvider;
        _kztProvider = kztProvider;
    }

    public async Task<decimal> CalculateCzkToKztAsync()
    {
        //паралельно!
        var czkTask = _czkProvider.GetRateToEurAsync();
        var kztTask = _kztProvider.GetRateToEurAsync();

        //čekáme na oba výsledky
        await Task.WhenAll(czkTask, kztTask);

        decimal czkRate = await czkTask;
        decimal kztRate = await kztTask;

        //kross kurz CZK/KZT
        return kztRate / czkRate;
    }
}