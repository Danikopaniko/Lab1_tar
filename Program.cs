using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;

namespace FlowerShop
{
    class Program
    {
        static void Main(string[] args)
        {
            double rosePrice = 50.0;
            double tulipPrice = 35.0;
            double lilyPrice = 45.0;

            Console.WriteLine("FLOWER PARADISE");
            Console.WriteLine("Квітковий магазин");

            Console.WriteLine("МЕНЮ ТОВАРІВ:");
            Console.WriteLine($"1. Троянди - {rosePrice} грн/шт");
            Console.WriteLine($"2. Тюльпани - {tulipPrice} грн/шт");
            Console.WriteLine($"3. Лілії - {lilyPrice} грн/шт");

            Console.WriteLine("Введіть кількість для кожного виду квітів:");

            Console.Write("Троянди: ");
            int roseQuantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Тюльпани: ");
            int tulipQuantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Лілії: ");
            int lilyQuantity = Convert.ToInt32(Console.ReadLine());

            double roseTotal = rosePrice * roseQuantity;
            double tulipTotal = tulipPrice * tulipQuantity;
            double lilyTotal = lilyPrice * lilyQuantity;

            double totalAmount = roseTotal + tulipTotal + lilyTotal;

            Random random = new Random();
            double discountPercent = random.Next(5, 16);
            double discountAmount = totalAmount * (discountPercent / 100.0);

            double bonus = Math.Sqrt(totalAmount) / 2.0;
            double amountToPay = totalAmount - discountAmount;

            totalAmount = Math.Round(totalAmount, 2);
            discountAmount = Math.Round(discountAmount, 2);
            amountToPay = Math.Round(amountToPay, 2);
            bonus = Math.Round(bonus, 2);

            Console.WriteLine("ЧЕК ПРОДАЖУ");

            if (roseQuantity > 0)
                Console.WriteLine($"Троянди ({roseQuantity} шт) - {roseTotal} грн");
            if (tulipQuantity > 0)
                Console.WriteLine($"Тюльпани ({tulipQuantity} шт) - {tulipTotal} грн");
            if (lilyQuantity > 0)
                Console.WriteLine($"Лілії ({lilyQuantity} шт) - {lilyTotal} грн");

            Console.WriteLine($"Загальна сума: {totalAmount} грн");
            Console.WriteLine($"Знижка {discountPercent}%: -{discountAmount} грн");
            Console.WriteLine($"Сума до оплати: {amountToPay} грн");
            Console.WriteLine($"Бонусні бали: {bonus} балів");

            Console.WriteLine("Дякуємо за покупку!");

            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}