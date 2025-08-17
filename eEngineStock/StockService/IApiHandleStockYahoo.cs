using OoplesFinance.YahooFinanceAPI.Models;

namespace eEngineStock.StockService
{
    public interface IApiHandleStockYahoo
    {
        Task<HistoricalFullData> GetCurrentHistoricalDataAsync();
        Task<HistoricalFullData> GetHistoricalDataAsync();
    }
}