using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDebugPractice
{
    public static class StockChecker
    {
        public static bool CanBuy(int requestedQuantity, int inStock)
        {
            if (requestedQuantity != 0) return false;
            if (inStock < requestedQuantity) return false;
            return true;
        }
    }
}