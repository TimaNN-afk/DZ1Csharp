using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ1Csharp
{
    internal static class Task3
    {
        private static uint _a;
        private static uint _b;

        private static void PrintingLines()
        {
            for (uint i = _a; i != _b + 1; i++)
            {
                for (uint j = 0; j != i; j++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }
        public static void WorkingUser()
        {
            var input = "";

            Console.WriteLine("\nЗадача 3. Программа выводящая в каждой новой строке ряд чисел введенные пользователем");
            while (true)
            {
                Console.Write("Введите начальное число диапазона: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _a))
                {
                    if (_a <= 0)
                    {
                        Console.WriteLine("Число должно быть положительное, введите еще раз");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("Неверный ввод, введите еще раз");
            }
            while (true)
            {
                Console.Write("Введите конечное число диапазона: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _b))
                {
                    if(_a > _b)
                    {
                        Console.WriteLine("Конец диапазона не может быть больше чем начало, введите еще раз");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("Неверный ввод, введите еще раз");
            }

            PrintingLines();
        }
    }
}
