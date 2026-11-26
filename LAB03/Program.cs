using System;
using System.Text;

namespace Lab03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int SquarePower = 2;
            const int Digits = 2;

            Console.WriteLine("=== Вартість поїздки таксі ===");
            Console.WriteLine();

            Console.Write("Відстань, км: ");
            bool okDistance = double.TryParse(Console.ReadLine(), out double distance);

            Console.Write("Тариф за 1 км, грн: ");
            bool okRate = decimal.TryParse(Console.ReadLine(), out decimal rate);

            Console.Write("Тариф подачі, грн: ");
            bool okCall = decimal.TryParse(Console.ReadLine(), out decimal callPrice);

            Console.Write("Час очікування, хв: ");
            bool okWait = double.TryParse(Console.ReadLine(), out double waitMinutes);

            Console.Write("Тариф очікування за 1 хв, грн: ");
            bool okWaitRate = decimal.TryParse(Console.ReadLine(), out decimal waitRate);

            Console.WriteLine();
            Console.WriteLine("Перевірка введення:");
            Console.WriteLine($"Відстань: {okDistance}, тариф: {okRate}, подача: {okCall}");
            Console.WriteLine($"Очікування: {okWait}, тариф очікування: {okWaitRate}");

            decimal distancePrice = (decimal)distance * rate;
            decimal waitPrice = (decimal)waitMinutes * waitRate;
            decimal total = callPrice;
            total += distancePrice;
            total += waitPrice;
            double pricePerKm = (double)total / distance;
            decimal roundedTotal = Math.Ceiling(total);
            double squareDistance = Math.Pow(distance, SquarePower);

            Console.WriteLine();
            Console.WriteLine($"{"Показник",-35}{"Значення",18}");
            Console.WriteLine(new string('-', 53));
            Console.WriteLine($"{"Відстань, км",-35}{distance,18:F1}");
            Console.WriteLine($"{"Вартість подачі, грн",-35}{callPrice,18:N2}");
            Console.WriteLine($"{"Вартість відстані, грн",-35}{distancePrice,18:N2}");
            Console.WriteLine($"{"Вартість очікування, грн",-35}{waitPrice,18:N2}");
            Console.WriteLine($"{"Разом, грн",-35}{total,18:N2}");
            Console.WriteLine($"{"Вартість 1 км, грн/км",-35}{pricePerKm,18:F2}");
            Console.WriteLine($"{"Округлено вгору, грн",-35}{roundedTotal,18:F0}");

            Console.WriteLine();
            Console.WriteLine("Перевірка округлень підсумку (грн):");
            Console.WriteLine($"{"Floor",12}{"Ceiling",12}{"Round",12}{"Truncate",12}");
            Console.WriteLine($"{Math.Floor(total),12:F2}{Math.Ceiling(total),12:F2}{Math.Round(total, Digits),12:F2}{Math.Truncate(total),12:F2}");

            Console.WriteLine();
            Console.WriteLine("Додатковий показник: квадрат відстані (км^2)");
            Console.WriteLine($"F2: {squareDistance:F2}");
            Console.WriteLine($"N2: {squareDistance:N2}");
            Console.WriteLine($"E3: {squareDistance:E3}");
        }
    }
}
