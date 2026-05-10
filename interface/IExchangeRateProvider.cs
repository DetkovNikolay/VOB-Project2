namespace project2_VOB.Interfaces;

public interface IExchangeRateProvider
{
    Task<decimal> GetRateToEurAsync();
}