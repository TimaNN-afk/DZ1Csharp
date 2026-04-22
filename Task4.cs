using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DZ1Csharp
{
    internal static class Task4
    {
        private static uint _n;


        private static uint NumberReversal()
        {
            var temp = _n;
            uint remains = 0, inversionN = 0;

            while (temp != 0)
            {
                remains = temp % 10;
                inversionN = (inversionN * 10) + remains;
                temp /= 10;
            }
            return inversionN;
        }
        public static void WorkingUser()
        {
            var input = "";

            Console.WriteLine("\nЗадача 4. Программа переворачивающее число введенное пользователем");
            do
            {
                Console.Write("Введите начальное число диапазона: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _n))
                {
                    if (_n <= 0)
                    {
                        Console.WriteLine("Число должно быть положительное, введите еще раз");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("Неверный ввод, введите еще раз");
            } while (true);
            Console.WriteLine($"Перевернутое число: {NumberReversal()}");
        }
    }
}
