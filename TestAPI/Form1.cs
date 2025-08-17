using eEngineStock.StockService;
using eEngineStock.SubEngine;
using OoplesFinance.YahooFinanceAPI;
using OoplesFinance.YahooFinanceAPI.Models;
using System.Threading.Tasks;
using EAIModel;
using Microsoft.ML;
using OoplesFinance.YahooFinanceAPI.Models;
namespace TestAPI
{
    public partial class Form1 : Form
    {
        private string _symbol = string.Empty;
        private YahooClient _yahooClient;
        public Form1()
        {
            InitializeComponent();
            _yahooClient = new YahooClient();
        }

        private async void button1_Click(object sender, EventArgs e)
        {

            try
            {
                _symbol = textBoxSym.Text.Trim().ToUpperInvariant();
                if (string.IsNullOrEmpty(_symbol))
                {
                    MessageBox.Show("Please enter a ticker symbol.");
                    return;
                }

                IApiHandleStockYahoo api = new ApiHandleStockYahoo(_symbol, _yahooClient);
                var hist = await api.GetHistoricalDataAsync();

        
                ICsvHelper csv = new CsvHelper<OoplesFinance.YahooFinanceAPI.Models.HistoricalChartInfo>($"Train.csv", "Train", hist.Prices);
                csv.SaveToCsv();

                await Task.Run(RetrainData);
                PredictData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void PredictData()
        {
            var resultPredictCloseValue = EAIModel.MLCloseValue.Predict();
            var resultPredictHighValue = EAIModel.MLHighValue.Predict();
            var resultPredictLowValue = EAIModel.MLLowValue.Predict();
            var resultPredictOpenValue = EAIModel.MLOpenValue.Predict();

            textBoxClose.Text = resultPredictCloseValue.Close[0].ToString();
            textBoxCloseL.Text = resultPredictCloseValue.Close_LB[0].ToString();
            textBoxCloseH.Text = resultPredictCloseValue.Close_UB[0].ToString();

            textBoxOpen.Text = resultPredictOpenValue.Open[0].ToString();
            textBoxOpenL.Text = resultPredictOpenValue.Open_LB[0].ToString();
            textBoxOpenH.Text = resultPredictOpenValue.Open_UB[0].ToString();

            textBoxLow.Text = resultPredictLowValue.Low[0].ToString();
            textBoxLowL.Text = resultPredictLowValue.Low_LB[0].ToString();
            textBoxLowH.Text = resultPredictLowValue.Low_UB[0].ToString();

            textBoxHigh.Text = resultPredictHighValue.High[0].ToString();
            textBoxHighL.Text = resultPredictHighValue.High_LB[0].ToString();
            textBoxHighH.Text = resultPredictHighValue.High_UB[0].ToString();

        }
        
        private void RetrainData()
        {

 
            
            string MLCloseNetModelPath = Path.GetFullPath(@"E:\eStockPredict\eAIModel\MachineLearningModel\ModelPredictCloseValue\MLCloseValue.mlnet");
            string MLHighNetModelPath = Path.GetFullPath(@"E:\eStockPredict\eAIModel\MachineLearningModel\ModelPredictHighValue\MLHighValue.mlnet");
            string MLLowNetModelPath = Path.GetFullPath(@"E:\eStockPredict\eAIModel\MachineLearningModel\ModelPredictLowValue\MLLowValue.mlnet");
            string MLOpenNetModelPath = Path.GetFullPath(@"E:\eStockPredict\eAIModel\MachineLearningModel\ModelPredictOpenValue\MLOpenValue.mlnet");


            EAIModel.MLCloseValue.Train(MLCloseNetModelPath);
            EAIModel.MLHighValue.Train(MLHighNetModelPath);
            EAIModel.MLLowValue.Train(MLLowNetModelPath);
            EAIModel.MLOpenValue.Train(MLOpenNetModelPath);
           
        }


    }
}
