using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CryptoResult.Models
{
    public class CurrencyModel : IModel, ICompactModel
    {
        #region ViewModels
        public int _Key { get; set; }
        public DateTime _Date { get; set; }
        public decimal ForexBuyingUSD { get; set; }
        public decimal ForexBuyingEUR { get; set; }
        public decimal ForexBuyingGBP { get; set; }
        public decimal ForexBuyingCNY { get; set; }

        public decimal ForexSellingUSD { get; set; }
        public decimal ForexSellingEUR { get; set; }
        public decimal ForexSellingGBP { get; set; }
        public decimal ForexSellingCNY { get; set; }

        public decimal BanknoteBuyingUSD { get; set; }
        public decimal BanknoteBuyingEUR { get; set; }
        public decimal BanknoteBuyingGBP { get; set; }
        public decimal BanknoteBuyingCNY { get; set; }

        public decimal BanknoteSellingUSD { get; set; }
        public decimal BanknoteSellingEUR { get; set; }
        public decimal BanknoteSellingGBP { get; set; }
        public decimal BanknoteSellingCNY { get; set; }
        #endregion
        #region Sql
        public string SelectQuery
        {
            get
            {
                return @"select  _Key,
	_Date,
    ForexBuyingUSD,
	ForexBuyingEUR ,
	ForexBuyingGBP ,
	ForexBuyingCNY ,
	ForexSellingUSD,
	ForexSellingEUR,
	ForexSellingGBP,
	ForexSellingCNY,
	BanknoteBuyingUSD ,
	BanknoteBuyingEUR ,
	BanknoteBuyingGBP ,
	BanknoteBuyingCNY ,
	BanknoteSellingUSD ,
	BanknoteSellingEUR ,
	BanknoteSellingGBP ,
	BanknoteSellingCNY from currency order by _Key asc";
            }
        }
        #endregion
    }
    public class CurrencyFilter : IFilterParameter
    {
        #region FilterModels
        public decimal? ForexBuyingUSD { get; set; }
        public decimal ForexBuyingEUR { get; set; }

        #endregion
    }
}