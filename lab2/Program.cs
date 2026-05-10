using System;

namespace lab2
{
    public class PositiveRealNumber
    {
        private int integerPart;
        private double fractionalPart;

        public PositiveRealNumber()
        {
            this.integerPart = 0;
            this.fractionalPart = 0.0;
        }

        public PositiveRealNumber(int integerPart, double fractionalPart)
        {
            Init(integerPart, fractionalPart);
        }

        public void Init(int integerPart, double fractionalPart)
        {
            if (integerPart < 0 || fractionalPart < 0 || fractionalPart >= 1)
            {
                throw new ArgumentException("Целая часть должна быть >= 0, дробная часть: 0 <= fractionalPart < 1");
            }
            this.integerPart = integerPart;
            this.fractionalPart = fractionalPart;
            Normalize();
        }

        public void Read()
        {
            while (true)
            {
                Console.Write("Введите целую часть (>= 0): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int intPart) && intPart >= 0)
                {
                    this.integerPart = intPart;
                    break;
                }
                else Console.WriteLine("Ошибка: целая часть должна быть целым числом >= 0");
            }
            while (true)
            {
                Console.Write("Введите дробную часть (0 <= дробь < 1): ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out double fracPart) && fracPart >= 0 && fracPart < 1)
                {
                    this.fractionalPart = fracPart;
                    break;
                }
                else Console.WriteLine("Ошибка: дробная часть должна быть числом в диапазоне [0, 1)");
            }
            Normalize();
        }

        public void Display()
        {
            double fullNumber = integerPart + fractionalPart;
            Console.WriteLine($"({integerPart} {fractionalPart:F1}) = {fullNumber:F3}");
        }

        public double FullNumber => integerPart + fractionalPart;

        public int IntegerPart
        {
            get => integerPart;
            set
            {
                if (value < 0) throw new ArgumentException("Целая часть должна быть >= 0");
                integerPart = value;
                Normalize();
            }
        }

        public double FractionalPart
        {
            get => fractionalPart;
            set
            {
                if (value < 0 || value >= 1) throw new ArgumentException("Дробная часть должна быть: 0 <= fractionalPart < 1");
                fractionalPart = value;
                Normalize();
            }
        }

        public int RoundToNearestInteger() => (int)Math.Round(FullNumber);

        public static PositiveRealNumber Add(PositiveRealNumber num1, PositiveRealNumber num2)
        {
            double sum = num1.FullNumber + num2.FullNumber;
            int resultIntegerPart = (int)sum;
            double resultFractionalPart = sum - resultIntegerPart;
            return new PositiveRealNumber(resultIntegerPart, resultFractionalPart);
        }

        private void Normalize()
        {
            if (fractionalPart >= 1.0)
            {
                int extraInteger = (int)fractionalPart;
                integerPart += extraInteger;
                fractionalPart -= extraInteger;
            }
            fractionalPart = Math.Round(fractionalPart, 3);
            if (fractionalPart >= 1.0)
            {
                integerPart += 1;
                fractionalPart = 0.0;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("РАБОТА С ПОЛОЖИТЕЛЬНЫМИ ВЕЩЕСТВЕННЫМИ ЧИСЛАМИ\n");
            PositiveRealNumber num1 = new PositiveRealNumber();
            PositiveRealNumber num2 = new PositiveRealNumber();
            Console.WriteLine("Ввод первого числа"); num1.Read();
            Console.WriteLine("\nВвод второго числа"); num2.Read();
            Console.WriteLine("\nВведенные числа");
            Console.Write("Число 1: "); num1.Display();
            Console.Write("Число 2: "); num2.Display();
            Console.WriteLine("\n Использование свойства FullNumber");
            Console.WriteLine($"Полное число 1: {num1.FullNumber:F3}");
            Console.WriteLine($"Полное число 2: {num2.FullNumber:F3}");
            Console.WriteLine("\nОкругление чисел");
            Console.WriteLine($"Округление числа 1: {num1.RoundToNearestInteger()}");
            Console.WriteLine($"Округление числа 2: {num2.RoundToNearestInteger()}");
            Console.WriteLine("\n=== Сложение чисел ===");
            PositiveRealNumber sum = PositiveRealNumber.Add(num1, num2);
            Console.Write("Результат сложения: "); sum.Display();
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}