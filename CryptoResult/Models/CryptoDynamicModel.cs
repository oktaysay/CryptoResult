using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CryptoResult.Models
{
    public class CryptoDynamicModel
    {
        public Dictionary<string, decimal> Prices { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> PricesGold { get; set; }
        public Dictionary<string, decimal> PricesGoldSatis { get; set; }
        public Dictionary<string, double> FibDestek { get; set; }
        public Dictionary<string, double> FibDirenc { get; set; }
        public Dictionary<string, decimal> BinanceKlinesResponse { get; set; }

        public CryptoDynamicModel()
        {
            PricesGold = new Dictionary<string, decimal>();
            PricesGoldSatis = new Dictionary<string, decimal>();
            FibDestek = new Dictionary<string, double>();
            FibDirenc = new Dictionary<string, double>();
            BinanceKlinesResponse = new Dictionary<string, decimal>();
        }

        public void AddPrice(string symbol, decimal price)
        {
            if (symbol.EndsWith("USDT"))
            {
                Prices[symbol] = price;
            }
        }
    }
}
