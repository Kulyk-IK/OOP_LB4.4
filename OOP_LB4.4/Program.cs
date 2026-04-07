using OOP_LB4_4;
using System;
using System.Text;
using Decimal = OOP_LB4_4.Decimal;

namespace OOP_LB4._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;

            Console.WriteLine("=== 1. Прямі виклики методів ===");
            var dec1 = new Decimal(42);
            var dec2 = new Decimal(18);

            Console.Write("dec1 = "); dec1.Display();
            Console.Write("dec2 = "); dec2.Display();

            Console.Write("Add:      "); dec1.Add(dec2).Display();
            Console.Write("Subtract: "); dec1.Subtract(dec2).Display();
            Console.Write("Multiply: "); dec1.Multiply(dec2).Display();
            Console.Write("Divide:   "); dec1.Divide(dec2).Display();

            Console.WriteLine();
            Console.WriteLine("=== 2. Оператори для Decimal ===");
            var d3 = (Decimal)dec1.Add(dec2);
            Decimal dA = new Decimal(100);
            Decimal dB = new Decimal(25);

            Console.Write("dA + dB = "); (dA + dB).Display();
            Console.Write("dA - dB = "); (dA - dB).Display();
            Console.Write("dA * dB = "); (dA * dB).Display();
            Console.Write("dA / dB = "); (dA / dB).Display();

            Console.WriteLine();
            Console.WriteLine("=== 3. Прямі виклики методів для Binary ===");
            var bin1 = new Binary(13);  // 13 -> 1101
            var bin2 = new Binary(5);   // 5  -> 101

            Console.Write("bin1 = "); bin1.Display();
            Console.Write("bin2 = "); bin2.Display();

            Console.Write("Add:      "); bin1.Add(bin2).Display();
            Console.Write("Subtract: "); bin1.Subtract(bin2).Display();
            Console.Write("Multiply: "); bin1.Multiply(bin2).Display();
            Console.Write("Divide:   "); bin1.Divide(bin2).Display();

            Console.WriteLine();
            Console.WriteLine("=== 4. Оператори для Binary ===");
            Binary bA = new Binary(14);  // 1110
            Binary bB = new Binary(3);   // 11

            Console.Write("bA + bB = "); (bA + bB).Display();
            Console.Write("bA - bB = "); (bA - bB).Display();
            Console.Write("bA * bB = "); (bA * bB).Display();
            Console.Write("bA / bB = "); (bA / bB).Display();

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("=== 5. Поліморфізм через базовий клас Integer ===");
            Integer[] numbers = new Integer[]
            {
                new Decimal(20),
                new Binary(6),
                new Decimal(99),
                new Binary(15)
            };

            Integer operand = new Decimal(4);

            foreach (var num in numbers)
            {
                // Отримуємо назву класу об'єкта
                string actualType = num.GetType().Name;

                Console.Write($"[{actualType}] Число: ");
                num.Display();

                Console.Write("  / 4 = ");
                var result = num.Divide(operand);

                if (result != null)
                    result.Display();
                else
                    Console.WriteLine("null (ділення на 0)");
            }
            Console.WriteLine();
            Console.WriteLine("=== 6. Оператори через базовий клас Integer ===");
            Integer iA = new Decimal(50);
            Integer iB = new Decimal(10);

            Console.Write("iA + iB = "); (iA + iB).Display();
            Console.Write("iA - iB = "); (iA - iB).Display();
            Console.Write("iA * iB = "); (iA * iB).Display();
            Console.Write("iA / iB = "); (iA / iB).Display();

            Console.WriteLine();
            Console.WriteLine("=== 7. Ланцюжок операцій ===");
            Decimal x = new Decimal(10);
            Decimal y = new Decimal(3);
            Decimal z = new Decimal(2);

            // (x + y) * z
            var step1 = (Decimal)x.Add(y);
            var step2 = (Decimal)step1.Multiply(z);
            Console.Write("(10 + 3) * 2 = "); step2.Display();

            // Через оператори: (x - z) / y
            var chain = (x - z);
            Console.Write("(10 - 2) за допомогою оператора = "); chain.Display();

            Console.WriteLine();
            Console.WriteLine("=== 8. Граничні випадки ===");

            // Ділення на нуль у Binary (повертає null)
            Binary zero = new Binary(0);
            var divByZero = bin1.Divide(zero);
            Console.WriteLine($"Ділення Binary на 0: {(divByZero == null ? "повернуто null" : "?")}");
 
            Decimal dZero = new Decimal(0);

            var sub = new Decimal(3).Subtract(new Decimal(99));
            Console.Write("3 - 99 = "); sub.Display();  

            Console.WriteLine();
            Console.WriteLine("=== 9. Введення з консолі (Read) ===");
            var inputDec = new Decimal();
            inputDec.Read();
            Console.Write("Введено: "); inputDec.Display();

            var inputBin = new Binary();
            inputBin.Read();
            Console.Write("Введено: "); inputBin.Display();

            Console.WriteLine();
            Console.WriteLine("=== Готово ===");
        }
    }
}
