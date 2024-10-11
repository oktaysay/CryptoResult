using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CryptoResult.Models
{
    public class PriceViewModel 
    {
        public decimal CurrentPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal MinPrice { get; set; }
        public decimal ConversionLine { get; set; }
        public decimal BaseLine { get; set; }
        public decimal LeadingSpanA { get; set; }
        public decimal LeadingSpanB { get; set; }
        public string Signal { get; set; }
        public decimal StopLossPrice { get; set; }
    }
}