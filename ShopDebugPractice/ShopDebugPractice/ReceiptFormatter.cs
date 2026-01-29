using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDebugPractice
{
    public static class ReceiptFormatter
    {
        public static string FormatTotal(decimal total)
        {
            string rub = ((int)total).ToString();
            string kop = ((int)(total * 100 % 100)).ToString("00");
            if (kop == "01") kop = "одна копейка";
            else if (kop == "02") kop = "две копейки";
            else kop = kop + " копеек";
            return $"Итого: {rub} руб. {kop}";
        }
    }
}