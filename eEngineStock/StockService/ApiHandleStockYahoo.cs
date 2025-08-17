using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using OoplesFinance.YahooFinanceAPI;
using OoplesFinance.YahooFinanceAPI.Enums;

namespace eEngineStock.StockService
{
    public class ApiHandleStockYahoo : IApiHandleStockYahoo
    {

        private string _symblo = string.Empty;
        private YahooClient _yahooClient;


        public ApiHandleStockYahoo(string symblo, YahooClient yahooClient)
        {
            _symblo = symblo;
            _yahooClient = yahooClient;
        }

        public async Task<OoplesFinance.YahooFinanceAPI.Models.HistoricalFullData> GetHistoricalDataAsync()
        {


            var historicaldata = await _yahooClient.GetAllHistoricalDataAsync(_symblo, DataFrequency.Daily, DateTime.Now.AddYears(-30));
            return historicaldata;


        }

        public async Task<OoplesFinance.YahooFinanceAPI.Models.HistoricalFullData> GetCurrentHistoricalDataAsync()
        {
            var currentday = DateTime.Now.DayOfWeek.ToString();
            if (currentday == "Saturday")
            {
                var historicaldata = await _yahooClient.GetAllHistoricalDataAsync(_symblo, DataFrequency.Daily, DateTime.Now.AddDays(-1));
                return historicaldata;
            }
            else if (currentday == "Sunday")
            {
                var historicaldata = await _yahooClient.GetAllHistoricalDataAsync(_symblo, DataFrequency.Daily, DateTime.Now.AddDays(-2));
                return historicaldata;
            }
            else
            {
                var historicaldata = await _yahooClient.GetAllHistoricalDataAsync(_symblo, DataFrequency.Daily, DateTime.Now);
                return historicaldata;
            }


        }


    }
}
