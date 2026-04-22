using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ1__C_
{
    internal static class Task1
    {
        private static int _a, _b, _c;
        private static bool checkingInput(string input, ref int side)
        {
            if (int.TryParse(input, out side))
            {
                if (int.Parse(input) <= 0)
                {
                    Console.WriteLine("Такая сторона невозможна, введите еще раз.");
                    return false;
                }
                return true;
            }
            else
            {
                Console.WriteLine("Вы ввели не число, введите еще раз.");
                return false;
            }
        }

        private static void Calculations()
        {
            int squareRows, squareCols, totalSquares, totalEmpty;

            if (_a < _c || _b < _c)
            {
                Console.WriteLine("Не один квадрат не сможет влезть в этот прямоугольник");
            }
            else
            {
                squareRows = _a / _c;
                squareCols = _b / _c;

                totalSquares = squareRows * squareCols;
                totalEmpty = _a * _b - totalSquares * _c * _c;

                Console.WriteLine($"Количество вмещаемых квадратов = {totalSquares}");
                Console.WriteLine($"Количество незанятой площади = {totalEmpty}");
            }
        }

        public static void WorkingUser()
        {
            var input = "";

            Console.WriteLine("\nЗадача 1. Программа считающая сколько квадратов поместиться в прямоугольнике.");

            do
            {
                Console.Write("Введите длину прямоугольника: ");
                input = Console.ReadLine();
            } while (!checkingInput(input, ref _a));

            do
            {
                Console.Write("Введите ширину прямоугольника: ");
                input = Console.ReadLine();
            } while (!checkingInput(input, ref _b));

            do
            {
                Console.Write("Введите сторону квадрата: ");
                input = Console.ReadLine();
            } while (!checkingInput(input, ref _c));

            Calculations();
        }
    }
}

