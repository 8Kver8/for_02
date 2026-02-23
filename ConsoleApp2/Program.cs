using System;

namespace SecondApp
{
    public class Logic
    {
        public static int Multiply(int x, int y)
        {
            int result = 0;
            for (int i = 0; i < y; i++)
            {
                result = result + x;
            }
            return result;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("введите первое число x: ");
            int x = Convert.ToInt32(Console.ReadLine());

            Console.Write("введите второе число y: ");
            int y = Convert.ToInt32(Console.ReadLine());

            int result = Logic.Multiply(x, y);

            Console.WriteLine("произведение двух чисел: " + result);
        }
    }
}