using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json.Linq;
using CryptoResult.Models;
using Microsoft.Ajax.Utilities;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Xml;
using Antlr.Runtime.Misc;
using System.Globalization;
using System.Drawing;
using System.Web.Helpers;
using System.Web.UI.DataVisualization.Charting;
using RestSharp;
using System.Numerics;
using System.Reflection;
using System.Xml.Linq;
using System;
using System.IO;
using System.Net;
using Newtonsoft.Json.Linq;
using System.Linq;
using OxyPlot;


namespace CryptoResult.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var model = CryptoResult();
            return View(model);
        }

        public ActionResult Currency()
        {
            var model = GetCurrency();

            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult LineKaraman44()
        {

            return View();
        }

        public CryptoDynamicModel CryptoResult()
        {

            var model = new CryptoDynamicModel();

            var fibDirenc = getFibonacciValues(69000, 15500, model);
            var fibDestek = getFibonacciValues(15500, 69000, model);
            var binanceKlines = getBinanceKlines("BTCUSDT", "4h", 6, model);
            var getGold = getPriceGold(model);
            var getCrypto = getCryptoResult(model);
            var getIchimoku = Task(model);

            return model;
        }

        public CryptoDynamicModel getCryptoResult(CryptoDynamicModel model)
        {

            string url = "https://api.binance.com/api/v3/ticker/price";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            StreamReader streamReader = new StreamReader(response.GetResponseStream());
            string responseString = streamReader.ReadToEnd();

            JArray jsonArray = JArray.Parse(responseString);
            foreach (var item in jsonArray)
            {
                string symbol = item["symbol"].ToString();
                decimal price = (decimal)item["price"];

                model.AddPrice(symbol, price);
            }
            return model;
        }

        public CryptoDynamicModel getPriceGold(CryptoDynamicModel model)
        {


            string urlXau = "https://finans.truncgil.com/today.json";


            HttpWebRequest requestXau = (HttpWebRequest)WebRequest.Create(urlXau);
            HttpWebResponse responseXau = (HttpWebResponse)requestXau.GetResponse();
            StreamReader streamReaderXau = new StreamReader(responseXau.GetResponseStream());
            string responseStringXau = streamReaderXau.ReadToEnd();
            dynamic json = JsonConvert.DeserializeObject(responseStringXau);

            model.PricesGold["Tam Altın Alış"] = decimal.Parse(json["tam-altin"].Alış.ToString(), new CultureInfo("tr-TR"));
            model.PricesGold["Yarım Altın Alış"] = decimal.Parse(json["yarim-altin"].Alış.ToString(), new CultureInfo("tr-TR"));
            model.PricesGold["Çeyrek Altın Alış"] = decimal.Parse(json["ceyrek-altin"].Alış.ToString(), new CultureInfo("tr-TR"));
            model.PricesGold["Gram Altın Alış"] = decimal.Parse(json["gram-altin"].Alış.ToString(), new CultureInfo("tr-TR"));

            model.PricesGoldSatis["Tam Altın Satış"] = decimal.Parse(json["tam-altin"].Satış.ToString(), new CultureInfo("tr-TR"));
            model.PricesGoldSatis["Yarım Altın Satış"] = decimal.Parse(json["yarim-altin"].Satış.ToString(), new CultureInfo("tr-TR"));
            model.PricesGoldSatis["Çeyrek Altın Satış"] = decimal.Parse(json["ceyrek-altin"].Satış.ToString(), new CultureInfo("tr-TR"));
            model.PricesGoldSatis["Gram Altın Satış"] = decimal.Parse(json["gram-altin"].Satış.ToString(), new CultureInfo("tr-TR"));

            return model;
        }

        public CryptoDynamicModel getFibonacciValues(int minValue, int maxValue, CryptoDynamicModel model)
        {
            double high = 0.0, low=0.0;
            double[] prices = new double[] { minValue, maxValue };
            if (minValue < maxValue)
            {
                 high = minValue;
                 low = maxValue;
            }
            else
            {
                 high = minValue;
                 low = maxValue;
            }
            double range = high - low;
            double[] retracementLevels = new double[] { 0.144, 0.236, 0.382, 0.5, 0.618, 0.707, 0.786,};
            double[] retracementValues = new double[retracementLevels.Length];
            for (int i = 0; i < retracementLevels.Length; i++)
            {
                retracementValues[i] = high - range * retracementLevels[i];
                if (minValue < maxValue)
                {
                    model.FibDestek["Fib " + retracementLevels[i]] = retracementValues[i];
                }
                else
                {
                    model.FibDirenc["Fib " + retracementLevels[i]] = retracementValues[i];

                }
            }
            return model;
        }

        public CryptoDynamicModel getBinanceKlines(string symbol, string interval, int limit, CryptoDynamicModel model)
        {
            var client = new RestClient("https://api.binance.com");
            var request = new RestRequest($"/api/v3/klines?symbol={symbol}&interval={interval}&limit={limit}", Method.Get);
            var response = client.Execute(request);

            var klines = JsonConvert.DeserializeObject<List<List<object>>>(response.Content);

            foreach (var kline in klines)
            {
                var date = DateTimeOffset.FromUnixTimeMilliseconds((long)kline[0]).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.BinanceKlinesResponse[date] = Convert.ToDecimal(kline[4]);
            }

            return model;
        }
        public PriceModel FetchPrices(PriceModel model)
        {
            string url = "https://api.binance.com/api/v3/ticker/price";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            StreamReader streamReader = new StreamReader(response.GetResponseStream());
            string responseString = streamReader.ReadToEnd();

            JArray jsonArray = JArray.Parse(responseString);
            foreach (var item in jsonArray)
            {
                string symbol = item["symbol"].ToString();
                decimal price = (decimal)item["price"];

                model.AddPrice(symbol, price);
            }
            return model;
        }


        public class PriceModel
        {
            private readonly Dictionary<string, List<decimal>> _prices = new Dictionary<string, List<decimal>>();

            public void AddPricesFromKlines(CryptoDynamicModel cryptoModel, string symbol)
            {
                if (!_prices.ContainsKey(symbol))
                {
                    _prices[symbol] = new List<decimal>();
                }

                foreach (var price in cryptoModel.BinanceKlinesResponse.Values)
                {
                    _prices[symbol].Add(price);
                }
            }

            public void AddPrice(string symbol, decimal price)
            {
                if (symbol.EndsWith("USDT"))
                {
                    if (!_prices.ContainsKey(symbol))
                    {
                        _prices[symbol] = new List<decimal>();
                    }

                    // Aynı fiyatın tekrar tekrar eklenmesini engelle
                    if (_prices[symbol].LastOrDefault() != price)
                    {
                        _prices[symbol].Add(price);
                    }
                }
            }

            public decimal GetPrice(string symbol)
            {
                if (_prices.ContainsKey(symbol) && _prices[symbol].Count > 0)
                {
                    return _prices[symbol].Last(); // Son fiyatı döndürür
                }
                return 0;
            }

            public decimal GetMaxPrice(string symbol, int period)
            {
                if (_prices.ContainsKey(symbol) && _prices[symbol].Count >= period)
                {
                    var recentPrices = _prices[symbol]
                        .Skip(Math.Max(0, _prices[symbol].Count - period)) // Dönem uzunluğu kadar son fiyatları al
                        .ToList();

                    return recentPrices.Max(); // Maksimum fiyatı döndür
                }
                else if (_prices.ContainsKey(symbol))
                {
                    return _prices[symbol].Max(); // Yeterli veri yoksa mevcut fiyatların maksimumunu döndür
                }
                return 0;
            }

            public decimal GetMinPrice(string symbol, int period)
            {
                if (_prices.ContainsKey(symbol) && _prices[symbol].Count >= period)
                {
                    var recentPrices = _prices[symbol]
                        .Skip(Math.Max(0, _prices[symbol].Count - period)) // Dönem uzunluğu kadar son fiyatları al
                        .ToList();

                    return recentPrices.Min(); // Minimum fiyatı döndür
                }
                else if (_prices.ContainsKey(symbol))
                {
                    return _prices[symbol].Min(); // Yeterli veri yoksa mevcut fiyatların minimumunu döndür
                }
                return 0;
            }
        }
      

        public CryptoDynamicModel Task(CryptoDynamicModel viewModel)
        {
                var symbol = "BTCUSDT";
                var cryptoModel = new CryptoDynamicModel();
                cryptoModel = getBinanceKlines(symbol, "4h", 8, cryptoModel); // 52 adet 1 saatlik kline al

                var priceModel = new PriceModel();
                priceModel.AddPricesFromKlines(cryptoModel, symbol);

                var currentPrice = priceModel.GetPrice(symbol);
                var maxPrice = priceModel.GetMaxPrice(symbol, 52);
                var minPrice = priceModel.GetMinPrice(symbol, 9);

                var conversionLine = (maxPrice + minPrice) / 2;
                var baseLine = (priceModel.GetMaxPrice(symbol, 26) + priceModel.GetMinPrice(symbol, 26)) / 2;
                var leadingSpanA = (conversionLine + baseLine) / 2;
                var leadingSpanB = (priceModel.GetMaxPrice(symbol, 52) + priceModel.GetMinPrice(symbol, 52)) / 2;

                string signal;
                decimal stopLossPrice = 0;
                decimal stopLossPercentage = 0.02m; // Stop-loss yüzdesi

                if (currentPrice > leadingSpanA && currentPrice > leadingSpanB)
                {
                    signal = "Alım sinyali: Fiyat bulutun üstünde.";
                    stopLossPrice = currentPrice * (1 - stopLossPercentage);
                }
                else if (currentPrice < leadingSpanA && currentPrice < leadingSpanB)
                {
                    signal = "Satış sinyali: Fiyat bulutun altında.";
                    stopLossPrice = currentPrice * (1 + stopLossPercentage);
                }
                else
                {
                    signal = "Nötr sinyal: Fiyat bulutun içinde veya trend belirsiz.";
                }



            viewModel.PriceViewModel.CurrentPrice = currentPrice;
            viewModel.PriceViewModel.MaxPrice = maxPrice;
            viewModel.PriceViewModel.MinPrice = minPrice;
            viewModel.PriceViewModel.ConversionLine = conversionLine;
            viewModel.PriceViewModel.BaseLine = baseLine;
            viewModel.PriceViewModel.LeadingSpanA = leadingSpanA;
            viewModel.PriceViewModel.LeadingSpanB = leadingSpanB;
            viewModel.PriceViewModel.Signal = signal;
            viewModel.PriceViewModel.StopLossPrice = stopLossPrice;

            return viewModel;
          }

        public CurrencyModel GetCurrency()
        {
            var model = new CurrencyModel();

            var currencyNode = "Tarih_Date/Currency[@Kod='{0}']";
            try
            {
                var xmlDocument = new XmlDocument();
                xmlDocument.Load("https://www.tcmb.gov.tr/kurlar/today.xml");
                {
                    model = new CurrencyModel
                    { 
                        _Date =  DateTime.Now,
                        ForexBuyingUSD = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexBuying", "USD")).InnerText.Replace('.', ',')),
                        ForexBuyingEUR = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexBuying", "EUR")).InnerText.Replace('.', ',')),
                        ForexBuyingGBP = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexBuying", "GBP")).InnerText.Replace('.', ',')),
                        ForexBuyingCNY = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexBuying", "CNY")).InnerText.Replace('.', ',')),

                        ForexSellingUSD = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexSelling", "USD")).InnerText.Replace('.', ',')),
                        ForexSellingEUR = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexSelling", "EUR")).InnerText.Replace('.', ',')),
                        ForexSellingGBP = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexSelling", "GBP")).InnerText.Replace('.', ',')),
                        ForexSellingCNY = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/ForexSelling", "CNY")).InnerText.Replace('.', ',')),

                        BanknoteBuyingUSD = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteBuying", "USD")).InnerText.Replace('.', ',')),
                        BanknoteBuyingEUR = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteBuying", "EUR")).InnerText.Replace('.', ',')),
                        BanknoteBuyingGBP = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteBuying", "GBP")).InnerText.Replace('.', ',')),
                        BanknoteBuyingCNY = xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteBuying", "CNY")).InnerText == "" ? 0
                       : Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteBuying", "CNY")).InnerText.Replace('.', ',')),

                        BanknoteSellingUSD = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteSelling", "USD")).InnerText.Replace('.', ',')),
                        BanknoteSellingEUR = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteSelling", "EUR")).InnerText.Replace('.', ',')),
                        BanknoteSellingGBP = Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteSelling", "GBP")).InnerText.Replace('.', ',')),
                        BanknoteSellingCNY = xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteSelling", "CNY")).InnerText == "" ? 0 :
                       Convert.ToDecimal(xmlDocument.SelectSingleNode(string.Format(currencyNode + "/BanknoteSelling", "CNY")).InnerText.Replace('.', ','))
                    };
                    return model;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return null;

        }

    }
    }
