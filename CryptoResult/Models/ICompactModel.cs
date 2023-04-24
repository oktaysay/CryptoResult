using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CryptoResult.Models
{
    public interface ICompactModel : IModel
    {
        string SelectQuery { get; }
    }
}