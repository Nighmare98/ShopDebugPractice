using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDebugPractice
{
    public static class DiscountCalculator
    {
        public static decimal CalculatePriceWithDiscount(decimal price, int discountPercent)
        {
            decimal discount = price * discountPercent / 100;
            return price + discount;  // Нужно проверить результат
        }
    }
}