using System;

class Program
{
    static void Main()
    {
        Console.Write("введите первое число x: ");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.Write("введите второе число y: ");
        int y = Convert.ToInt32(Console.ReadLine());

        int result = 0;
        for (int i = 0; i < y; i++)
        {
            result = result + x;
        }

        Console.WriteLine("произведение двух чисел: " + result);
    }
}