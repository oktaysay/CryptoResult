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
            double[] retracementLevels = new double[] { 0.144, 0.236, 0.382, 0.5, 0.618, 0.707, 0.786 };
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