using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ1__C_
{
    internal static class Task2
    {
        private static uint _months = 0;
        private static double _p;
        private static double _amount = 10000d;

        private static void Counting()
        {
            while (_amount < 11000)
            {
                _months++;
                _amount *= _p;
            }
        }
        public static void WorkingUser()
        {
            var input = "";

            Console.WriteLine("\nЗадача 2. Программа определяющая когда вклад превысит 110000 рублей");
            while (true) 
            {
                Console.Write("Введите p в диапазоне от 0 до 25: ");
                input = Console.ReadLine();
                if (double.TryParse(input, out _p))
                {
                    if (_p < 0 || _p > 25)
                    {
                        Console.WriteLine("Введенное p вне диапазона, введите еще раз");
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                Console.WriteLine("Неверный ввод, введите еще раз");
            } 
            _p = _p / 100 + 1;
            Counting();
            Console.WriteLine($"Количество месяцев: {_months}");
            Console.WriteLine($"Итоговый размер вклада: {_amount.ToString("0.00")} рублей");
        }
    }
}