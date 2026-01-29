using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDebugPractice
{
    public static class ProductFinder
    {
        public static string FindMostExpensiveProduct(string[] products, decimal[] prices)
        {
            decimal maxPrice = 0;
            string maxProduct = "";
            for (int i = 0; i < products.Length; i++)
            {
                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxProduct = products[i];
                }
            }
            return maxProduct + " - " + maxPrice.ToString("C");
        }
    }
}