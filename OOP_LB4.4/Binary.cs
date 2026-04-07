using OOP_LB4_4;
using System;
using System.Linq;

namespace OOP_LB4._4
{
    public class Binary : Integer
    {
        public Binary() : base(0b0) { }
        public Binary(int value) : base(int.Parse(Convert.ToString(value, 2))) { }

        private int BinaryArrayToInt(int[] digits)
        {
            // Масив бітів -> десяткове ціле (напр. [1,0,1] -> 5)
            int result = 0;
            foreach (int bit in digits)
            {
                result = result * 2 + bit;
            }
            return result;
        }

        private Binary FromInt(int value)
        {
            string binaryStr = Convert.ToString(value, 2);
            Binary result = new Binary();
            result.Number = Array.ConvertAll(
                binaryStr.ToCharArray(), c => (int)Char.GetNumericValue(c)
            );
            return result;
        }

        public override void Display()
        {
            Console.WriteLine($"{string.Join("", _number)} (bin)");
        }

        public override void Read()
        {
            Console.Write("Введіть двійкове число (лише 0 і 1): ");
            string input = Console.ReadLine();

            if (!input.All(c => c == '0' || c == '1'))
            {
                Console.WriteLine("Некоректне двійкове число.");
                return;
            }

            _number = Array.ConvertAll(
                input.ToCharArray(),
                c => (int)Char.GetNumericValue(c)
            );
        }

        public override Integer Add(Integer other)
        {
            int num1 = BinaryArrayToInt(base.Number);
            int num2 = BinaryArrayToInt(other.Number);
            return FromInt(num1 + num2);
        }

        public override Integer Subtract(Integer other)
        {
            int num1 = BinaryArrayToInt(base.Number);
            int num2 = BinaryArrayToInt(other.Number);
            return FromInt(Math.Abs(num1 - num2));
        }

        public override Integer Multiply(Integer other)
        {
            int num1 = BinaryArrayToInt(base.Number);
            int num2 = BinaryArrayToInt(other.Number);
            return FromInt(num1 * num2);
        }

        public override Integer Divide(Integer other)
        {
            int num1 = BinaryArrayToInt(base.Number);
            int num2 = BinaryArrayToInt(other.Number);

            if (num2 == 0)
                return null;

            return FromInt(num1 / num2);
        }

        public static Binary operator +(Binary left, Binary right) { return (Binary)left.Add(right); }
        public static Binary operator -(Binary left, Binary right) { return (Binary)left.Subtract(right); }
        public static Binary operator *(Binary left, Binary right) { return (Binary)right.Multiply(left); }
        public static Binary operator /(Binary left, Binary right) { return (Binary)left.Divide(right); }
    }
}
