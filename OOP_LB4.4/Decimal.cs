using System;
using System.Linq;

namespace OOP_LB4_4
{
    public class Decimal : Integer
    {
        public Decimal() : base(0){ }
        public Decimal(int num) : base(num) { }

        private int ToInt(int[] digits) =>
            int.Parse(string.Join("", digits));

        private Decimal FromInt(int value)
        {
            Decimal result = new Decimal();
            result.Number = Array.ConvertAll(
                value.ToString().ToCharArray(),
                c => (int)Char.GetNumericValue(c)
            );
            return result;
        }

        public override void Display()
        {
            Console.WriteLine($"{string.Join("", _number)} (dec)");
        }

        public override void Read()
        {
            Console.Write("Введіть десяткове число: ");
            string input = Console.ReadLine();

            if (!input.All(char.IsDigit))
            {
                Console.WriteLine("Некоректне десяткове число!");
                return;
            }
                
            _number = Array.ConvertAll(
                input.ToCharArray(),
                c => (int)Char.GetNumericValue(c)
            );
        }

        public override Integer Add(Integer other) =>
            FromInt(ToInt(base.Number) + ToInt(other.Number));

        public override Integer Subtract(Integer other) =>
            FromInt(Math.Abs(ToInt(base.Number) - ToInt(other.Number)));

        public override Integer Multiply(Integer other) =>
            FromInt(ToInt(base.Number) * ToInt(other.Number));

        public override Integer Divide(Integer other)
        {
            int num2 = ToInt(other.Number);
            if (num2 == 0)
            {
                Console.WriteLine("Ділення на нуль.");
                return null;
            }
            return FromInt(ToInt(base.Number) / num2);
        }

        public static Decimal operator +(Decimal left, Decimal right) { return (Decimal)left.Add(right); }
        public static Decimal operator -(Decimal left, Decimal right) { return (Decimal)left.Subtract(right); }
        public static Decimal operator *(Decimal left, Decimal right) { return (Decimal)right.Multiply(left); }
        public static Decimal operator /(Decimal left, Decimal right) { return (Decimal)left.Divide(right); }
    }
}
