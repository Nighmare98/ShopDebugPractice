using System;

namespace ShopDebugPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            // Тест драйвер — выбираем модуль для проверки
            Console.WriteLine("Модуль 1:");
            Console.WriteLine(DiscountCalculator.CalculatePriceWithDiscount(1500m, 15));

            Console.WriteLine("\nМодуль 2:");
            string[] names = { "Хлеб", "Молоко", "Сыр", "Масло" };
            decimal[] prices = { 45.50m, 78.00m, 650.00m, 320.00m };
            Console.WriteLine(ProductFinder.FindMostExpensiveProduct(names, prices));

            Console.WriteLine("\nМодуль 3:");
            Console.WriteLine(StockChecker.CanBuy(5, 3));
            Console.WriteLine(StockChecker.CanBuy(0, 10));

            Console.WriteLine("\nМодуль 4:");
            Console.WriteLine(ReceiptFormatter.FormatTotal(1250.01m));
        }
    }
}