using System;
using System.Diagnostics.Eventing.Reader;

namespace OOP_LB4_4
{
    public abstract class Integer
    {
        protected int[] _number;

        public Integer() { _number = new int[] { 0 }; }
        public Integer(int num)
        {
            if (num < 10 && num >= 0) {
                _number = new int[] { num }; 
            }
            else
            {
                int numberLength = (int)Math.Floor((Math.Log10(num) + 1));
                _number = new int[numberLength];

                for (int i = _number.Length - 1; i >= 0; i--)
                {
                    _number[i] = num % 10;
                    num /= 10;
                }
            } 
        }

        public virtual Integer Add(Integer other) { return null; }
        public virtual Integer Subtract(Integer other) {return null; }
        public virtual Integer Multiply(Integer other) { return null; }
        public virtual Integer Divide(Integer other) { return null; }

        public virtual void Display()
        {
            Console.WriteLine(string.Join("", _number));
        }

        public virtual void Read()
        {
            Console.Write("Введіть число: ");
            string input = Console.ReadLine();

            _number = Array.ConvertAll(
                input.ToCharArray(),
                c => (int)Char.GetNumericValue(c)
            );
        }

        public static Integer operator +(Integer left, Integer right) { return left.Add(right); }
        public static Integer operator -(Integer left, Integer right) {return left.Subtract(right); }
        public static Integer operator *(Integer left, Integer right) {return right.Multiply(left); }
        public static Integer operator /(Integer left, Integer right) {return left.Divide(right); }
        public int[] Number
        {
            get => _number;
            set => _number = value;
        }
    }
}
